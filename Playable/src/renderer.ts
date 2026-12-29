// Draws meshes with plain WebGL. The shader is Vivid.shader of the Unity project, and the camera
// frames the board the way BoardView.cs does.
import type { MeshBuilder } from './geometry.ts';

export type Rgb = readonly [number, number, number];
export type Point3 = readonly [number, number, number];

export interface Mesh {
  readonly vertices: WebGLBuffer;
  readonly triangles: WebGLBuffer;
  readonly count: number;
}

export interface Look {
  color: Rgb;
  isIce?: boolean;
  /** Hides everything beyond a plane on the board: normal x, normal z and distance. */
  clip?: Point3;
}

/** A rotation is around all three axes, in radians. */
export interface Pose {
  position: Point3;
  scale?: number;
  rotation?: Point3;
}

export interface Rect {
  left: number;
  top: number;
  width: number;
  height: number;
}

const VERTEX_SHADER = `
attribute vec3 position;
attribute vec3 normal;
uniform mat4 model;
uniform mat4 view;
varying vec3 worldPosition;
varying vec3 worldNormal;
void main() {
  vec4 world = model * vec4(position, 1.0);
  worldPosition = world.xyz;
  worldNormal = mat3(model[0].xyz, model[1].xyz, model[2].xyz) * normal;
  gl_Position = view * world;
}`;

const FRAGMENT_SHADER = `
precision highp float;
uniform vec3 color;
uniform vec3 clip;
uniform vec2 iceOrigin;
uniform float ice;
uniform float flatColor;
varying vec3 worldPosition;
varying vec3 worldNormal;

vec2 randomPoint(vec2 cell) {
  return fract(sin(vec2(dot(cell, vec2(127.1, 311.7)), dot(cell, vec2(269.5, 183.3)))) * 43758.5);
}

// Splits the surface into random pieces. The lines between them are the cracks.
vec3 addCracks(vec3 base, vec2 point) {
  vec2 cell = floor(point);
  vec2 nearest = vec2(0.0);
  float first = 8.0;
  float second = 8.0;
  for (int x = -1; x <= 1; x++) {
    for (int y = -1; y <= 1; y++) {
      vec2 neighbour = cell + vec2(float(x), float(y));
      float d = length(neighbour + randomPoint(neighbour) - point);
      if (d < first) { second = first; first = d; nearest = neighbour; }
      else { second = min(second, d); }
    }
  }
  float crack = 1.0 - smoothstep(0.02, 0.06, second - first);
  return mix(base * (0.92 + 0.16 * randomPoint(nearest).x), vec3(1.0), 0.55 * crack);
}

void main() {
  if (dot(worldPosition.xz, clip.xy) > clip.z) discard;

  // 1 on flat tops, more on edges facing the top of the screen, less on the front.
  vec3 normal = normalize(worldNormal);
  float tone = mix(dot(normal, vec3(-0.15, 0.75, 0.55)) / 0.75, 1.0, flatColor);
  vec3 surface = pow(color, vec3(2.2));
  if (ice > 0.5) {
    surface = addCracks(surface, worldPosition.xz * 1.1 + iceOrigin * 5.3);
    surface *= mix(0.65, 1.0, clamp(normal.y, 0.0, 1.0));
  }
  vec3 result = surface * mix(vec3(0.42, 0.40, 0.50), vec3(1.0), clamp(tone, 0.0, 1.0));
  result = mix(result, clamp(result * 1.7 + 0.1, 0.0, 1.0), clamp((tone - 1.0) * 2.5, 0.0, 1.0));
  gl_FragColor = vec4(pow(result, vec3(1.0 / 2.2)), 1.0);
}`;

const FIELD_OF_VIEW = (57 * Math.PI) / 180;
const TILT = (75 * Math.PI) / 180;
const NEAR = 0.5;
const FAR = 120;
const MAX_PIXEL_RATIO = 2;
const NO_CLIP: Point3 = [0, 0, 1];

const FORWARD: Point3 = [0, -Math.sin(TILT), Math.cos(TILT)];
const UP: Point3 = [0, Math.cos(TILT), Math.sin(TILT)];

export class Renderer {
  private readonly canvas: HTMLCanvasElement;
  private readonly gl: WebGLRenderingContext;
  private readonly program: WebGLProgram;
  private readonly uniforms: Record<string, WebGLUniformLocation | null> = {};
  private eye: [number, number, number] = [0, 10, 0];
  private width = 1;
  private height = 1;
  // The point of the page that the lens looks at. Off-centre boards would lean to one side otherwise.
  private centerX = 0;
  private centerY = 0;

  constructor(canvas: HTMLCanvasElement) {
    this.canvas = canvas;
    const gl = canvas.getContext('webgl', { alpha: true, antialias: true, stencil: true });
    if (!gl) throw new Error('WebGL is not available.');
    this.gl = gl;

    this.program = gl.createProgram()!;
    for (const [type, source] of [[gl.VERTEX_SHADER, VERTEX_SHADER], [gl.FRAGMENT_SHADER, FRAGMENT_SHADER]] as const) {
      const shader = gl.createShader(type)!;
      gl.shaderSource(shader, source);
      gl.compileShader(shader);
      gl.attachShader(this.program, shader);
    }
    gl.bindAttribLocation(this.program, 0, 'position');
    gl.bindAttribLocation(this.program, 1, 'normal');
    gl.linkProgram(this.program);
    if (!gl.getProgramParameter(this.program, gl.LINK_STATUS)) throw new Error(gl.getProgramInfoLog(this.program) ?? 'Shader error');
    for (const name of ['model', 'view', 'color', 'clip', 'iceOrigin', 'ice', 'flatColor'])
      this.uniforms[name] = gl.getUniformLocation(this.program, name);
    gl.enableVertexAttribArray(0);
    gl.enableVertexAttribArray(1);
  }

  createMesh(builder: MeshBuilder): Mesh {
    const { gl } = this;
    const vertices = gl.createBuffer()!;
    gl.bindBuffer(gl.ARRAY_BUFFER, vertices);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(builder.vertices), gl.STATIC_DRAW);
    const triangles = gl.createBuffer()!;
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, triangles);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, new Uint16Array(builder.triangles), gl.STATIC_DRAW);
    return { vertices, triangles, count: builder.triangles.length };
  }

  deleteMesh(mesh: Mesh): void {
    this.gl.deleteBuffer(mesh.vertices);
    this.gl.deleteBuffer(mesh.triangles);
  }

  /** Finds the closest camera position that keeps all corners of the board inside an area of the page. */
  frame(corners: readonly Point3[], area: Rect): void {
    this.width = this.canvas.clientWidth;
    this.height = this.canvas.clientHeight;
    this.centerX = area.left + area.width / 2;
    this.centerY = area.top + area.height / 2;
    const ratio = Math.min(window.devicePixelRatio || 1, MAX_PIXEL_RATIO);
    this.canvas.width = Math.round(this.width * ratio);
    this.canvas.height = Math.round(this.height * ratio);

    let near = 1;
    let far = 100;
    for (let i = 0; i < 20; i++) {
      const distance = (near + far) / 2;
      const bounds = this.placeEye(corners, distance);
      if (bounds && bounds.width <= area.width && bounds.height <= area.height) far = distance;
      else near = distance;
    }
    this.placeEye(corners, far);
  }

  begin(): void {
    const { gl } = this;
    gl.viewport(0, 0, this.canvas.width, this.canvas.height);
    gl.clearColor(0, 0, 0, 0);
    gl.stencilMask(0xff);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT | gl.STENCIL_BUFFER_BIT);
    gl.enable(gl.DEPTH_TEST);
    gl.useProgram(this.program);
    gl.uniformMatrix4fv(this.uniforms.view, false, this.viewMatrix());
  }

  draw(mesh: Mesh, pose: Pose, look: Look): void {
    const { gl, uniforms } = this;
    gl.uniformMatrix4fv(uniforms.model, false, modelMatrix(pose));
    gl.uniform3fv(uniforms.color, look.color);
    gl.uniform3fv(uniforms.clip, look.clip ?? NO_CLIP);
    gl.uniform2f(uniforms.iceOrigin, pose.position[0], pose.position[2]);
    gl.uniform1f(uniforms.ice, look.isIce ? 1 : 0);
    this.drawTriangles(mesh);
  }

  /** Draws a line around a mesh, also where something else hides it. "outline" is a bigger copy of the mesh. */
  drawOutline(mesh: Mesh, outline: Mesh, pose: Pose, color: Rgb): void {
    const { gl } = this;
    gl.disable(gl.DEPTH_TEST);
    gl.enable(gl.STENCIL_TEST);
    gl.stencilFunc(gl.ALWAYS, 1, 0xff);
    gl.stencilOp(gl.KEEP, gl.KEEP, gl.REPLACE);
    gl.colorMask(false, false, false, false);
    this.draw(mesh, pose, { color });

    gl.stencilFunc(gl.NOTEQUAL, 1, 0xff);
    gl.stencilOp(gl.KEEP, gl.KEEP, gl.KEEP);
    gl.colorMask(true, true, true, true);
    gl.uniform1f(this.uniforms.flatColor, 1);
    this.draw(outline, pose, { color });

    gl.uniform1f(this.uniforms.flatColor, 0);
    gl.disable(gl.STENCIL_TEST);
    gl.enable(gl.DEPTH_TEST);
  }

  /** Where a point of the board is on the page. */
  toPage([x, y, z]: Point3): { x: number; y: number; pixelsPerUnit: number } | undefined {
    const offset: Point3 = [x - this.eye[0], y - this.eye[1], z - this.eye[2]];
    const depth = dot(offset, FORWARD);
    if (depth <= 0) return undefined;
    const pixelsPerUnit = this.height / (2 * Math.tan(FIELD_OF_VIEW / 2) * depth);
    return { x: this.centerX + offset[0] * pixelsPerUnit, y: this.centerY - dot(offset, UP) * pixelsPerUnit, pixelsPerUnit };
  }

  /** The opposite of toPage, for points at a known height above the board. */
  toBoard(pageX: number, pageY: number, height: number): { x: number; y: number } {
    const scale = (2 * Math.tan(FIELD_OF_VIEW / 2)) / this.height;
    const right = (pageX - this.centerX) * scale;
    const up = (this.centerY - pageY) * scale;
    const distance = (height - this.eye[1]) / (FORWARD[1] + UP[1] * up);
    return { x: this.eye[0] + right * distance, y: this.eye[2] + (FORWARD[2] + UP[2] * up) * distance };
  }

  // Centres the board on the area and returns what it covers there.
  private placeEye(corners: readonly Point3[], distance: number): Rect | undefined {
    const middle = corners.reduce<[number, number, number]>((sum, c) => [sum[0] + c[0] / corners.length, sum[1] + c[1] / corners.length, sum[2] + c[2] / corners.length], [0, 0, 0]);
    this.eye = [middle[0] - FORWARD[0] * distance, middle[1] - FORWARD[1] * distance, middle[2] - FORWARD[2] * distance];
    const unitsPerPixel = (2 * distance * Math.tan(FIELD_OF_VIEW / 2)) / this.height;
    let bounds = this.getBounds(corners);
    for (let i = 0; i < 4 && bounds; i++) {
      const right = (bounds.left + bounds.width / 2 - this.centerX) * unitsPerPixel;
      const up = -(bounds.top + bounds.height / 2 - this.centerY) * unitsPerPixel;
      this.eye = [this.eye[0] + right, this.eye[1] + UP[1] * up, this.eye[2] + UP[2] * up];
      bounds = this.getBounds(corners);
    }
    return bounds;
  }

  private getBounds(corners: readonly Point3[]): Rect | undefined {
    const points = corners.map(corner => this.toPage(corner));
    if (points.some(p => !p)) return undefined;
    const xs = points.map(p => p!.x);
    const ys = points.map(p => p!.y);
    const left = Math.min(...xs);
    const top = Math.min(...ys);
    return { left, top, width: Math.max(...xs) - left, height: Math.max(...ys) - top };
  }

  private drawTriangles(mesh: Mesh): void {
    const { gl } = this;
    gl.bindBuffer(gl.ARRAY_BUFFER, mesh.vertices);
    gl.vertexAttribPointer(0, 3, gl.FLOAT, false, 24, 0);
    gl.vertexAttribPointer(1, 3, gl.FLOAT, false, 24, 12);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, mesh.triangles);
    gl.drawElements(gl.TRIANGLES, mesh.count, gl.UNSIGNED_SHORT, 0);
  }

  // View and projection in one matrix, column by column.
  private viewMatrix(): Float32Array {
    const zoom = 1 / Math.tan(FIELD_OF_VIEW / 2);
    const zoomX = (zoom * this.height) / this.width;
    const depthScale = (FAR + NEAR) / (FAR - NEAR);
    const depthOffset = (-2 * FAR * NEAR) / (FAR - NEAR);
    const up = -dot(UP, this.eye);
    const forward = -dot(FORWARD, this.eye);
    const shiftX = (2 * this.centerX) / this.width - 1;
    const shiftY = 1 - (2 * this.centerY) / this.height;
    return new Float32Array([
      zoomX, 0, 0, 0,
      FORWARD[1] * shiftX, UP[1] * zoom + FORWARD[1] * shiftY, FORWARD[1] * depthScale, FORWARD[1],
      FORWARD[2] * shiftX, UP[2] * zoom + FORWARD[2] * shiftY, FORWARD[2] * depthScale, FORWARD[2],
      forward * shiftX - this.eye[0] * zoomX, up * zoom + forward * shiftY, forward * depthScale + depthOffset, forward,
    ]);
  }
}

const dot = (a: Point3, b: Point3) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];

function modelMatrix({ position, scale = 1, rotation = [0, 0, 0] }: Pose): Float32Array {
  const [sx, sy, sz] = rotation.map(Math.sin);
  const [cx, cy, cz] = rotation.map(Math.cos);
  return new Float32Array([
    scale * cy * cz, scale * cy * sz, -scale * sy, 0,
    scale * (sx * sy * cz - cx * sz), scale * (sx * sy * sz + cx * cz), scale * sx * cy, 0,
    scale * (cx * sy * cz + sx * sz), scale * (cx * sy * sz - sx * cz), scale * cx * cy, 0,
    position[0], position[1], position[2], 1,
  ]);
}
