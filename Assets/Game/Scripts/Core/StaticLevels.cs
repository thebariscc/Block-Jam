using System;
using System.Collections.Generic;
using System.Linq;

namespace BlockJam.Core
{
    /// <summary>
    /// The fixed levels, from easiest to hardest. Each comment gives the level number and the drags of
    /// a solution, counting one drag as moving a block anywhere it can reach. In the trickier levels
    /// it also tells how many drags it takes at the most demanding moment to let the next block leave.
    /// </summary>
    public static class StaticLevels
    {
        // The same for every level for now.
        private const int TimeLimitSeconds = 120;

        public static IReadOnlyList<LevelData> CreateAll() => new[]
        {
            // 1: 3 drags
            Level("Y P G", "Purple Top 0 2, Green Bottom 2 2, Yellow Right 2 2",
                "..BB",
                "A...",
                "A...",
                "..C.",
                ".CC."),

            // 2: 4 drags
            Level("B Y R B", "Yellow Bottom 1 1, Red Bottom 2 2, Blue Right 3 2",
                "AA..",
                "AA..",
                "....",
                "BC..",
                ".CDD"),

            // 3: 5 drags
            Level("B O O P P", "Orange Left 2 2, Blue Right 0 1, Purple Right 3 2",
                "A...",
                ".BCC",
                "..CC",
                "D..E",
                "D..."),

            // 4: 8 drags
            Level("B B P O R O", "Purple Top 0 2, Red Left 2 3, Orange Right 0 3, Blue Right 3 2",
                ".A...",
                "AA.BC",
                "..D.E",
                "FFDEE",
                "FF..E"),

            // 5: 7 drags
            Level("R B G G O R", "Blue Top 3 2, Green Bottom 3 2, Orange Right 0 2, Red Right 2 3",
                "..AA.",
                "BBAA.",
                "C..DE",
                "CC..F",
                "C..FF"),

            // 6: 9 drags
            Level("G G P P G O R R", "Green Top 0 2, Red Bottom 0 3, Orange Left 3 3 5, Purple Right 4 2 5",
                ".ABCD",
                "AABCD",
                "EEBB.",
                "E..FG",
                "HH.FG",
                "HH.FF"),

            // 7: 10 drags
            Level("R O R R P R O Y", "Yellow Top 0 2 7, Purple Bottom 4 1 6, Orange Left 3 2, Red Right 1 4",
                "AAA.B",
                ".CADD",
                "CCEFD",
                "CGGFF",
                "HHGG.",
                "HH..."),

            // 8: 10 drags
            Level("O G B G Y G G O", "Green Top 0 3 3, Orange Bottom 1 4, Yellow Left 0 2, Blue Right 1 3 3",
                "AABB.",
                "AAC.D",
                ".ECCD",
                "EECFF",
                "G..HF",
                "G.HHH"),

            // 9: 9 drags
            Level("P B O G B B O G", "Purple Top 0 3 7, Blue Top 3 2, Orange Left 4 2 5, Green Right 4 2",
                "AA.BB",
                "CA.BB",
                "DDEEF",
                "DDEEF",
                "GGG.F",
                "...HH"),

            // 10: 14 drags, up to 2 before a block can leave
            Level("G O1 R B O B B G R", "Red Top 5 2, Green Bottom 1 3 7, Blue Left 3 2 4, Orange Right 3 2",
                "AABBBC.",
                "AA.DDEE",
                ".F.DDEE",
                "GGHHHII",
                "GGHHHII"),

            // 11: 15 drags, up to 2 before a block can leave
            Level("P P R2 B B B R Y B Y", "Purple Top 2 2 8, Yellow Bottom 0 3 6, Blue Left 4 3, Red Right 3 3",
                ".ABBC",
                "DAABC",
                "DAEEC",
                "F..EE",
                "FGGHH",
                "F.IHJ",
                "IIIJJ"),

            // 12: 13 drags, up to 2 before a block can leave
            Level("O8 R G O R G R G G B", "Orange Top 2 2 8, Blue Bottom 0 1, Red Left 1 2 5, Green Right 3 3",
                "AA.BB",
                "AACCC",
                "D.CCC",
                "EEFGH",
                "EFFFH",
                "III.H",
                "IIIJ."),

            // 13: 19 drags, up to 2 before a block can leave
            Level("G P R3 O R R G G O O", "Purple Top 0 2 6, Orange Top 2 2 7, Red Bottom 1 4, Green Left 0 3",
                "..ABB",
                ".AABB",
                "CDAEF",
                ".EEEF",
                "GHHIJ",
                "GHHIJ",
                "GGIIJ"),

            // 14: 21 drags, up to 4 before a block can leave
            Level("R R O O O R O3 R Y G", "Green Top 0 4 9, Red Left 0 2 5, Orange Left 2 4, Yellow Right 1 2 4",
                "AABBCC",
                "DDBB..",
                "DDEEEF",
                "DDGEFF",
                "HHIIJ.",
                "HHIJJJ"),

            // 15: 15 drags, up to 2 before a block can leave
            Level("B B Y Y R G R R Y3 R", "Blue Top 0 2 7, Yellow Top 3 3, Red Bottom 2 4, Green Left 0 2 7",
                "AABBCD",
                ".ABEDD",
                "FFEEED",
                "FFGE..",
                "H.IIIJ",
                "HHHIJJ"),

            // 16: 16 drags, up to 2 before a block can leave
            Level("O Y P O B2 P P Y B B Y", "Orange Top 0 2, Yellow Top 3 2 2, Purple Left 3 2 2, Blue Right 0 2 2",
                "AABBCC",
                "ADBBCC",
                "AEBBFF",
                "EE.GH.",
                "IIJJK.",
                "IIJJKK"),

            // 17: 15 drags, up to 2 before a block can leave
            Level("G G3 P Y P Y R P G G", "Yellow Top 0 2 8, Green Bottom 2 4, Red Left 2 2 7, Purple Right 4 2",
                "AABCCC",
                "AABBDE",
                "FFBGDE",
                "FFHHD.",
                ".IHHJ.",
                "IIIJJJ"),

            // 18: 18 drags, up to 3 before a block can leave
            Level("O P B R6 P P B B B G B", "Purple Top 0 3 6, Orange Top 3 2, Red Bottom 1 2 9, Green Left 2 2 9, Blue Right 0 3",
                "A.BBBC",
                "DEEEFF",
                "DDEGFF",
                "D.GGHI",
                "JJJ.HK",
                "JJJKKK"),

            // 19: 23 drags, up to 4 before a block can leave
            Level("B R1 Y G B B Y R R P", "Yellow Top 0 2 3, Green Bottom 0 2 5, Red Bottom 2 4, Purple Left 3 1 6, Blue Right 0 4 7",
                "AABBCC",
                ".DEF.C",
                "GDEFFC",
                "GGEEHH",
                "GII.HH",
                "IIJJHH"),

            // 20: 14 drags, up to 2 before a block can leave
            Level("B Y B R G Y Y2 G O O", "Yellow Top 2 3, Red Bottom 0 3 5, Orange Bottom 3 3 5, Blue Right 0 2 8, Green Right 3 3",
                "A.BB..",
                "ACBBDD",
                ".CEFFF",
                "GGEFFF",
                "GHEIJJ",
                "GIIIJJ"),

            // 21: 18 drags, up to 3 before a block can leave
            Level("O7 B R R2 O Y R O R O B O", "Red Top 4 2, Yellow Bottom 2 2 4, Orange Left 3 3 7, Blue Right 2 3 4",
                "ABB.CC",
                "A.B.CC",
                "AADECC",
                "FGHEEI",
                "FGHHEI",
                "FFJJKK",
                "LLJJKK"),

            // 22: 18 drags, up to 2 before a block can leave
            Level("O P G G Y P G P8 Y Y R7 Y", "Green Top 2 2, Yellow Bottom 0 4, Red Bottom 4 2 7, Purple Left 2 3 8, Orange Right 1 3 11",
                "AABCCD",
                "AABCCD",
                "AABCC.",
                "EFGHI.",
                "EFGHHH",
                "E.GJKK",
                "LLJJJK"),

            // 23: 16 drags, up to 2 before a block can leave
            Level("G5 P Y G G P R R P1 Y O Y P", "Red Top 3 3 5, Orange Bottom 1 2, Yellow Left 2 3 10, Purple Right 1 2 1, Green Right 3 4 5",
                "AABCC.",
                "ADDECF",
                "ADDE.F",
                "GGGHII",
                "JGHHII",
                "JKHLMM",
                "JKK.MM"),

            // 24: 25 drags, up to 5 before a block can leave
            Level("B O O G G G R P G7 P R G", "Orange Top 2 3 2, Purple Top 5 2 5, Red Bottom 3 3, Blue Left 0 1 4, Green Left 1 3 7",
                "AA.BCCC",
                "DDEEEFC",
                "DDE.FFF",
                "DDG.HFI",
                "JJGKKKI",
                "JJGKKKL"),

            // 25: 14 drags, up to 2 before a block can leave
            Level("G O B O O O O R8 R G R", "Orange Top 2 2, Red Bottom 0 2 8, Green Left 1 2 6, Blue Right 6 1 5",
                "AABB..",
                "AA.BCD",
                "EE.F.D",
                "EEFFGH",
                "EEFIHH",
                "JJJIKK",
                "JJJIKK"),

            // 26: 22 drags, up to 2 before a block can leave
            Level("R O O R G G3 R G O P P3 Y", "Orange Top 2 4, Green Bottom 0 2 7, Red Bottom 2 3 3, Purple Left 1 3 7, Yellow Right 0 2 6",
                "ABBCCC",
                "ABBDEC",
                "A.DDEF",
                "GHHIFF",
                "GHHI.J",
                "KKKILJ",
                "KKK.LJ"),

            // 27: 17 drags, up to 3 before a block can leave
            Level("O O Y R1 R R G G R O B", "Blue Top 2 3 8, Green Bottom 1 1 8, Orange Left 2 3 5, Red Right 0 3 1, Yellow Right 3 4",
                "A.BBCC",
                "ADDBCC",
                "AEDDCC",
                "EEEFFF",
                "GEHIII",
                "JJHI..",
                "JJHKKK"),

            // 28: 19 drags, up to 2 before a block can leave
            Level("Y P Y2 O B Y R B R R O O", "Purple Top 2 3 3, Blue Bottom 0 1 4, Orange Bottom 3 3 9, Yellow Left 4 3, Red Right 1 4 4",
                "AA.BBB",
                "ACCDBE",
                "FC.DGE",
                "HCIDGE",
                "HIIJJJ",
                "HIKLLJ",
                "KKKLL."),

            // 29: 27 drags, up to 5 before a block can leave
            Level("R5 G Y G B3 Y Y R G B R G", "Green Top 0 3 8, Blue Top 3 3 3, Red Bottom 1 3 5, Yellow Right 4 3",
                "A.BBBC",
                ".DDDCC",
                "E.FFFC",
                "EGGGHH",
                "EGIJJJ",
                "IIIKKK",
                "LLLKKK"),

            // 30: 17 drags, up to 2 before a block can leave
            Level("B1 G B P B O R B P B R", "Green Top 1 3, Purple Bottom 3 2 9, Red Left 3 4 6, Blue Right 0 4 1, Orange Right 5 2 6",
                "ABBBCD",
                "AB.EED",
                "A.FEE.",
                "FFFEE.",
                "GGHHHI",
                "GGJJJI",
                "GGJKK."),

            // 31: 24 drags, up to 3 before a block can leave
            Level("R O B1 O G P R P P O P G R", "Orange Bottom 1 2 5, Red Bottom 5 2 8, Purple Left 0 3, Green Left 3 2 11, Blue Right 0 1",
                ".AABBCD",
                "EAABB.D",
                "EFGHHHD",
                "FFGI.JJ",
                "KLIIMJJ",
                "KKKMMJJ"),

            // 32: 21 drags, up to 3 before a block can leave
            Level("O G P G B Y B Y B B4 B B B", "Yellow Top 2 3 7, Blue Bottom 1 4, Green Left 1 2 9, Purple Left 3 4 12, Orange Right 2 2 11",
                ".AAA.B",
                "CDDBBB",
                "CDDEEF",
                "C.GHHF",
                "IIGHFF",
                "JJGHKL",
                "JMMLLL"),

            // 33: 26 drags, up to 3 before a block can leave
            Level("P R Y P Y P B R1 P Y Y Y B", "Red Top 1 4, Yellow Bottom 3 2, Purple Left 2 4 9, Blue Right 0 3 7",
                "AAABB.",
                "AAABBC",
                "DDEFCC",
                "GHHHIC",
                "GJJHI.",
                "G.JKIL",
                "MMJKKL"),

            // 34: 25 drags, up to 5 before a block can leave
            Level("Y B2 B B O R P R Y P P4 P R", "Blue Top 2 4, Red Left 0 2 4, Yellow Left 2 2 11, Purple Right 0 2 4, Orange Right 4 2 3",
                "AAABCD",
                ".EBBBD",
                "EEFB.D",
                "GGFFFH",
                "GIIIJH",
                "KKILJM",
                "KKLLLM"),

            // 35: 21 drags, up to 2 before a block can leave
            Level("Y Y O R R G B B Y Y G Y Y5", "Orange Top 0 2 6, Blue Top 3 3 11, Green Bottom 1 3 9, Yellow Left 0 4, Red Right 3 2 7",
                "A.B.CC",
                "ADBEEE",
                "ADB.FF",
                "GHH.FF",
                "IHHJK.",
                "ILLLMM",
                "ILLLMM"),

            // 36: 24 drags, up to 3 before a block can leave
            Level("R R O R B4 O P R G Y O6 B O", "Yellow Top 1 1 11, Red Top 3 3, Purple Bottom 0 2 10, Green Left 0 3 12, Blue Right 0 3 4, Orange Right 4 3 6",
                "AABBBC",
                "AAB.DC",
                "EEFGGC",
                "HHHGG.",
                "IJKKLM",
                "IJKKLM",
                "IJKK.M"),

            // 37: 25 drags, up to 3 before a block can leave
            Level("R R R Y G B R G B R R Y2 P", "Purple Bottom 1 2 8, Green Bottom 4 2 9, Blue Left 3 1 11, Yellow Left 5 2, Red Right 5 2",
                "AABBBC",
                "AADBCC",
                "E.DFFF",
                "EEGGHH",
                "EIIIHH",
                "JKLLM.",
                "J.LLMM"),

            // 38: 21 drags, up to 3 before a block can leave
            Level("O P Y R10 P P G B P P P P R", "Red Top 0 3 10, Yellow Top 3 3 8, Blue Top 6 1 7, Green Bottom 2 2 9, Purple Right 0 3, Orange Right 5 1 10",
                "AAABBCC",
                "DD.BEEF",
                "DGG.EHF",
                "IIGJEHK",
                "IIGJLHK",
                "MM.LLLK"),

            // 39: 25 drags, up to 5 before a block can leave
            Level("R R B R B11 R R O8 R P Y G R", "Red Top 0 3, Yellow Top 4 2 9, Green Bottom 0 2 7, Orange Bottom 2 1 8, Blue Right 0 3 11, Purple Right 5 1 10",
                "AABBCD",
                "AABCCD",
                "EFFGHD",
                "E.GGG.",
                "EIJJKK",
                "LIIMKK",
                "LLIMMM"),

            // 40: 19 drags, up to 2 before a block can leave
            Level("Y G G Y O Y P B R1 B R P P", "Blue Top 1 3 9, Red Bottom 1 2 1, Purple Bottom 4 2 3, Green Left 2 2 11, Yellow Right 0 3 6, Orange Right 4 3",
                ".AAAB.",
                ".ABBB.",
                "CCDDEE",
                "FFDDEG",
                "FHHIJG",
                "FKKLLM",
                ".KKLLM"),

            // 41: 22 drags, up to 3 before a block can leave
            Level("Y G B O O7 G3 B10 G Y R O G Y", "Orange Top 1 2 7, Blue Top 3 3 10, Yellow Bottom 1 3, Red Bottom 5 1 12, Green Left 2 3",
                "ABCDEE",
                "ABCCEE",
                "AACFFG",
                ".HHFFG",
                "IIJFFG",
                "KI.LMM",
                "K.LLMM"),

            // 42: 25 drags, up to 3 before a block can leave
            Level("G3 R O Y G G B G Y B B P4 Y", "Yellow Top 1 3 6, Red Bottom 0 2 5, Blue Bottom 3 3 10, Orange Left 0 2 6, Purple Left 2 2 4, Green Right 2 4",
                "AABB.C",
                "DDEFFC",
                "DDG.FH",
                "GGGIFH",
                "JJJKHH",
                "JLKKKM",
                "LL.KMM"),

            // 43: 20 drags, up to 3 before a block can leave
            Level("R7 B O R10 B P3 B G G Y G Y R", "Red Top 0 3 10, Blue Top 3 2 7, Yellow Bottom 3 2 4, Green Left 0 4, Orange Right 0 3 6, Purple Right 4 2 3",
                ".AAAB",
                ".ACCC",
                "DDCCC",
                "DEFFG",
                "HIFGG",
                "HIJJG",
                "HIJJ.",
                "KKLMM",
                "KKL.M"),

            // 44: 28 drags, up to 6 before a block can leave
            Level("B P O3 O5 Y O B G R G G R O", "Red Top 0 2 5, Blue Top 3 2 3, Purple Bottom 2 3 5, Yellow Left 1 2 12, Green Right 0 3, Orange Right 3 3 5",
                "AABCC.",
                "DABEE.",
                "DDBBEF",
                "DGGHFF",
                "IIGJKK",
                "ILMMKK",
                "ILMMKK"),

            // 45: 19 drags, up to 2 before a block can leave
            Level("G R B R B Y P7 R R R R R B", "Blue Top 0 3 7, Red Bottom 3 4, Purple Right 0 2 10, Green Right 2 3 12, Yellow Right 5 1 10",
                ".A.BCCD",
                ".AEBBCC",
                "FFEB.GG",
                "HHHII.J",
                "KKLIMMJ",
                "KKLLMJJ"),

            // 46: 22 drags, up to 3 before a block can leave
            Level("G P O5 O G R B Y O O R O B O3", "Green Top 0 2 10, Purple Bottom 3 3 7, Orange Left 0 3, Red Right 0 2 8, Yellow Right 2 3, Blue Right 6 2 12",
                "AABBBC",
                "A.BDDC",
                "AEEDDC",
                "FFEGHH",
                "FFGGGH",
                "IJJ.KH",
                "ILLLK.",
                "IMMNN."),

            // 47: 23 drags, up to 3 before a block can leave
            Level("R G B1 B1 P P G4 B O P Y Y Y O", "Green Top 0 3 4, Orange Bottom 1 2 12, Purple Bottom 4 2 4, Red Left 5 3, Yellow Right 2 2 9, Blue Right 5 3 1",
                "ABBCCC",
                "AABB.D",
                ".AEEDD",
                "FFG..D",
                "FFHHII",
                "FFJHHI",
                "KKLMMN",
                "KKLMMN"),

            // 48: 28 drags, up to 4 before a block can leave
            Level("P O G P3 O R G10 O B G9 Y O P P", "Blue Top 0 2 8, Red Bottom 0 2 9, Purple Bottom 2 3, Green Left 1 2 10, Orange Left 3 3, Yellow Right 3 3 13",
                "ABBCCD",
                "EEBCCD",
                "EEFFGG",
                "H..FGG",
                "HIIFJJ",
                "HKIJJL",
                "KKMNNL",
                ".KM.NN"),

            // 49: 34 drags, up to 6 before a block can leave
            Level("R B R B P B R B Y Y G G3 B3 G3", "Green Bottom 0 3 3, Blue Left 1 2 7, Yellow Right 1 2 12, Purple Right 3 2 6, Red Right 5 3",
                "AABCC",
                "AAB.C",
                "DDEEC",
                "DFEEG",
                "HFIII",
                "JJJKI",
                "JLKKK",
                "LLLMM",
                "NL.MM"),

            // 50: 18 drags, up to 2 before a block can leave
            Level("B O R P R B Y R6 B G3 O G G O", "Purple Bottom 5 1 12, Yellow Left 0 2 12, Blue Left 3 2, Green Right 0 2 3, Orange Right 3 2 6, Red Right 5 3 6",
                "AABBCC",
                ".ADECC",
                "F.DEG.",
                "FFDEGH",
                "..IIHH",
                "JJII.H",
                "KKLMMM",
                "KLLLNM"),

            // 51: 26 drags, up to 4 before a block can leave
            Level("O O10 P O10 R B R2 B G R Y B B B", "Orange Top 0 3 10, Green Top 3 2 8, Yellow Bottom 0 4 8, Purple Left 2 2 10, Blue Right 0 4, Red Right 5 3",
                "AAB.CC",
                "DABE.C",
                "DD.EEF",
                "GGHEII",
                "GJKKKI",
                "L.KKKI",
                "LMMNNN",
                "LMMNNN"),

            // 52: 21 drags, up to 3 before a block can leave
            Level("G1 P G B G1 R P B G Y G O B", "Blue Top 0 2 8, Orange Top 2 2 11, Green Bottom 3 3 1, Red Left 0 3 12, Purple Left 7 1 6, Yellow Right 1 3",
                "ABBBCC",
                ".DDEEC",
                "FFFEEG",
                "FFFEE.",
                "HH.IJJ",
                "HHIIJ.",
                "KKLLMM",
                "KKLLMM"),

            // 53: 25 drags, up to 3 before a block can leave
            Level("B Y10 P B O P G4 Y Y6 B G P Y B", "Orange Bottom 1 1, Yellow Bottom 2 2 10, Green Left 2 3 4, Blue Right 0 2 6, Purple Right 4 3",
                "AABBC.",
                "DDBECF",
                "DDG.CF",
                "HGGIFF",
                "JJGIKK",
                "JJ.ILL",
                "MMNNLL",
                "MM.NLL"),

            // 54: 29 drags, up to 6 before a block can leave
            Level("R O11 B G4 B G O B P B Y Y Y Y", "Red Top 2 4 13, Orange Bottom 0 3 11, Green Left 1 3 4, Yellow Left 4 2 6, Blue Right 0 4, Purple Right 5 2 10",
                "AAABCC",
                "DAEEFC",
                "DDEEFC",
                "DGGGFH",
                "IIJJJH",
                "IIJJJ.",
                "KL.MNN",
                "KLMMMN"),

            // 55: 21 drags, up to 2 before a block can leave
            Level("O O G O O G P G B Y B R6 R P", "Blue Top 0 2 4, Yellow Top 2 2 8, Red Bottom 1 2 6, Green Bottom 3 2 8, Purple Left 0 2 12, Orange Left 5 2",
                "AABBC",
                "ADDD.",
                "EEEFF",
                "EGGFH",
                "IGGFH",
                "I.JJ.",
                "IKKLL",
                ".K.LL",
                "MMNNN"),

            // 56: 22 drags, up to 3 before a block can leave
            Level("G6 O R O O O R O B Y10 G O P P", "Orange Top 1 3, Blue Bottom 0 2 10, Red Left 1 1 8, Yellow Left 2 2 13, Green Left 6 2 6, Purple Right 0 3 10",
                "A.BBCC",
                "DDEBFF",
                ".DEGFF",
                ".DEHH.",
                "IIJJHK",
                "IIJLLK",
                "MMMLLN",
                "MMMLLN"),

            // 57: 28 drags, up to 4 before a block can leave
            Level("P O R Y2 P R Y P G P O G O4 Y", "Purple Top 0 3, Green Top 4 2 12, Orange Bottom 2 3 9, Red Left 2 3 7, Yellow Right 4 2",
                "AABCDE",
                "AABCCE",
                "FFBCGG",
                "FFHHGG",
                "IIJKKL",
                "II.KKL",
                "..MKK.",
                "MMMNNN"),

            // 58: 22 drags, up to 3 before a block can leave
            Level("P R P6 B6 P G B O B O G O O Y", "Red Top 0 2 12, Purple Top 2 4 6, Green Bottom 0 2 4, Orange Bottom 2 3, Yellow Left 1 3 12, Blue Right 3 3 9",
                "AA.BCC",
                "AABBCC",
                "DDBEEE",
                "DDFGEH",
                "IIGGGH",
                "IIJJ.H",
                "KKJLMN",
                "KK..MN"),

            // 59: 30 drags, up to 6 before a block can leave
            Level("O R Y O O B1 Y G Y1 Y B O P5 B", "Yellow Top 1 2 1, Red Top 3 3, Blue Bottom 0 4 5, Green Left 0 3 5, Orange Left 3 2 9, Purple Right 3 3 9",
                "AAABBC",
                ".DDBBC",
                "EDDBBC",
                "FGGHII",
                "FGHHII",
                "FJJKKK",
                "LJMMKN",
                "LJMM.N"),

            // 60: 24 drags, up to 3 before a block can leave
            Level("Y G P Y1 B Y R O Y B R G B R", "Green Top 1 2 5, Purple Bottom 4 2 10, Orange Left 2 1, Blue Left 4 3 7, Red Right 1 2 11, Yellow Right 3 2 1",
                ".AAABB",
                "CAAA.B",
                "CDDEFF",
                "CCDGGF",
                ".HHHII",
                ".JJ..I",
                "KKLLMM",
                "KNLLMM"),

            // 61: 25 drags, up to 3 before a block can leave
            Level("Y7 R2 Y R O O1 R P G R Y R G P P", "Green Top 1 1 13, Purple Bottom 0 3 7, Red Bottom 4 1 2, Yellow Left 0 3 7, Orange Left 4 2",
                "ABC.D",
                ".CCCD",
                "EECFG",
                "EEHHG",
                "..HHG",
                "IJKKL",
                "IJKML",
                "INKML",
                "NNNMO"),

            // 62: 23 drags, up to 3 before a block can leave
            Level("B G Y6 Y B R6 O P2 P R Y G Y P P", "Blue Top 0 4, Red Top 4 3 6, Purple Bottom 0 3 2, Yellow Bottom 4 3 6, Orange Left 4 3 14, Green Right 3 4 12",
                "AAABBCD",
                "EE.FFGG",
                "EE.FHGG",
                "IJJJHGG",
                "I.KLHMM",
                "IKKL.MM",
                "NNNLOOO"),

            // 63: 28 drags, up to 4 before a block can leave
            Level("G4 O3 G G G P Y G Y R B3 R R B B", "Green Top 3 3, Purple Bottom 2 3 14, Yellow Left 0 3 12, Red Left 3 4 9, Blue Right 0 2, Orange Right 2 1 8",
                "AAABCDD",
                "EFFGC.H",
                "EEGGGII",
                ".JJJKII",
                "LLJ..MM",
                "LLNNOOM",
                "LLNNOOM"),

            // 64: 30 drags, up to 6 before a block can leave
            Level("Y Y R R10 G B3 R B O G G P O P B3", "Yellow Top 0 3 6, Orange Top 5 2 10, Purple Bottom 0 1 8, Blue Bottom 2 4 3, Red Left 0 3 12, Green Right 0 4",
                "AABCCD.",
                "ABBCCDE",
                "AFGGDDE",
                "FFFHHHE",
                "IIJKKKL",
                "IIMMNO.",
                "IIMMOOO"),

            // 65: 23 drags, up to 2 before a block can leave
            Level("G P P P P O P O B G R8 R8 P R O", "Green Top 1 3, Orange Bottom 1 3 11, Blue Left 1 2 14, Purple Left 4 3, Red Right 5 3 8",
                "..AAAB",
                ".CC.AB",
                "DDC.EB",
                "FFGGGH",
                "FFIGHH",
                "JJJKHL",
                "JMMKKL",
                "NMMKOO",
                "NNNOO."),

            // 66: 27 drags, up to 4 before a block can leave
            Level("G Y Y O Y R Y G O7 P Y5 O Y B G7", "Yellow Top 2 3, Purple Bottom 0 3 13, Red Bottom 3 3 6, Green Left 2 3 10, Blue Left 5 2 14, Orange Right 3 4 7",
                ".AABBB.",
                "CCCDDEE",
                ".FFDDEE",
                "GGGDDEE",
                ".HHHIJJ",
                "KHHHLMJ",
                "NNOLLMM"),

            // 67: 26 drags, up to 3 before a block can leave
            Level("R G R G Y4 B B G Y R R P7 Y Y7 O", "Green Top 1 3, Blue Bottom 1 2 12, Purple Bottom 3 2 14, Red Left 2 3, Yellow Left 6 3 7, Orange Right 6 2 7",
                "A.BBB",
                "C.BBB",
                "CDDEE",
                "CDFFE",
                "GHHF.",
                "GIIJ.",
                "KILLM",
                "NNLOM",
                "NNOOO"),

            // 68: 26 drags, up to 3 before a block can leave
            Level("R R O O5 R B4 R B G B R B Y P O", "Red Top 0 4, Green Bottom 5 2 14, Orange Left 2 2 11, Purple Left 4 3 10, Yellow Right 0 2 9, Blue Right 3 3",
                ".AA.BCC",
                "DDABBBC",
                "DDEFFGH",
                "IJEKLGH",
                "IIELLLH",
                "IM.NLOO",
                ".MMNNOO"),

            // 69: 34 drags, up to 6 before a block can leave
            Level("R O Y O G R G2 O O G G P G2 P P12", "Red Top 0 3, Yellow Top 5 2 11, Purple Bottom 2 2 12, Orange Left 0 3 2, Green Right 2 3 2",
                "AAABCDD",
                "AEECCDD",
                "FGHHIII",
                "FGHHIJJ",
                "KGLMMJJ",
                "KLL.MNN",
                "OOL.MNN"),

            // 70: 25 drags, up to 3 before a block can leave
            Level("R Y O R G O Y O O2 P O B12 O O G9", "Green Top 0 2 9, Yellow Top 2 2, Orange Top 4 3 2, Red Left 1 3 12, Purple Left 4 2 11, Blue Right 5 2 12",
                "ABCCC.D",
                "ABBEE.D",
                "F.GHIID",
                "F.GJJI.",
                "FF.JJKK",
                "LMMMNNK",
                "LLOONNK"),

            // 71: 30 drags, up to 4 before a block can leave
            Level("Y G R O B G Y G P11 B Y3 Y Y Y R11", "Purple Top 1 1 11, Orange Top 3 3 14, Red Bottom 1 3 11, Blue Bottom 5 2 9, Green Left 3 3 6, Yellow Right 0 4",
                "ABBBCC.",
                "DDEBCC.",
                ".DEF.GG",
                "HHHFIGG",
                "JJFFIGG",
                "JJKKKLL",
                "MNOOOLL"),

            // 72: 24 drags, up to 4 before a block can leave
            Level("B O R Y O P B Y O11 G10 Y Y3 Y Y Y", "Green Top 0 4 10, Blue Top 5 1 8, Purple Bottom 1 2 11, Red Bottom 3 1 7, Orange Left 1 2 11, Yellow Right 1 4",
                "ABBBCDD",
                "EBFFCDD",
                "EEFFG.H",
                "IJ.KK.H",
                "JJJKKLL",
                "MMMNNLL",
                "MOON.LL"),

            // 73: 29 drags, up to 5 before a block can leave
            Level("R O R G3 G3 B G Y G B5 R O B B B", "Green Top 0 3, Blue Bottom 1 2, Red Left 2 3 12, Orange Left 6 3 9, Yellow Right 0 2 11",
                "AABBC",
                "DDECC",
                "DFECG",
                ".HHGG",
                ".HHGI",
                "JJ.II",
                "KJLMI",
                "KNLOO",
                "KNNO."),

            // 74: 34 drags, up to 7 before a block can leave
            Level("R10 R B B6 G G P6 O B B Y Y O O R10 O", "Green Top 4 2 13, Orange Bottom 1 3, Yellow Bottom 4 2 4, Red Left 3 2 10, Purple Right 4 2 15, Blue Right 6 3 6",
                "AAABBC",
                "AD.EBC",
                "FGEE.C",
                "FGHE.I",
                "FHHJJI",
                "KKHLJI",
                "KKMMJN",
                "OOMMPP",
                "OOMMPP"),

            // 75: 22 drags, up to 3 before a block can leave
            Level("P B Y Y11 G B O Y P O B O R G G", "Yellow Top 0 3 11, Red Top 3 1 14, Purple Bottom 0 3 9, Green Bottom 3 3 6, Orange Left 3 3, Blue Right 3 3 3",
                "AABBCDD",
                "AAEECDF",
                ".GEECDF",
                ".GHHHIF",
                "JJJ.HIK",
                "LLMN..K",
                "LL.NNOK"),

            // 76: 30 drags, up to 4 before a block can leave
            Level("G G8 P B P Y P B O4 R G B Y P Y P", "Green Top 0 3 10, Purple Bottom 2 4, Orange Left 0 1 8, Blue Left 4 3 13, Yellow Right 0 2, Red Right 6 2 8",
                "AAABCDD",
                "E.FFCDG",
                "EEFFHDG",
                "IE..HJJ",
                "KKKHHJJ",
                "KKKLLMM",
                "NNNLLOO",
                "PPPLLO."),

            // 77: 29 drags, up to 5 before a block can leave
            Level("R13 B Y3 G B9 Y Y Y P G P P Y R R P", "Blue Bottom 3 2 9, Purple Left 1 3, Red Left 4 4 13, Green Right 0 3 11, Yellow Right 4 3",
                ".ABCDDD",
                "EEBFGDH",
                "EEBGGGH",
                "EEIIGJ.",
                "KKIIJJJ",
                "KKLMNNO",
                "P.LMNNO",
                "P.LLNNO"),

            // 78: 26 drags, up to 4 before a block can leave
            Level("O P O P B G8 R2 Y P O O R R B R R", "Purple Top 0 3 13, Blue Bottom 1 2, Yellow Bottom 3 1 7, Red Bottom 4 3, Orange Left 2 3 8, Green Right 4 3 12",
                "AABBB..",
                "AABCCCD",
                "EFFGCHD",
                "EFIGGJ.",
                "EFI.GJK",
                "LLMNNJK",
                "LLMNOOO",
                "LLPPOOO"),

            // 79: 32 drags, up to 7 before a block can leave
            Level("P O O O Y5 O9 G G R O G O P P B", "Orange Top 3 2 9, Red Bottom 2 2 1, Green Left 1 3 2, Blue Right 0 2, Yellow Right 3 3 5, Purple Right 6 2 6",
                "AABCD",
                "EFFGD",
                "EFGGG",
                "HIIGJ",
                "HHKKJ",
                "..KKJ",
                "LLKKM",
                "NNOOO",
                "NNOOO"),

            // 80: 25 drags, up to 3 before a block can leave
            Level("G4 G B R O G B G G G Y G5 R P G Y", "Orange Top 0 2 11, Green Top 2 4, Red Bottom 0 2 8, Yellow Bottom 3 4 11, Blue Left 5 2 11, Purple Right 4 2 10",
                "A.BBBCC",
                "DDBBBEC",
                "FGGGHEE",
                "IJJKKE.",
                "IJJKK..",
                "II.L..M",
                "NNOPPMM",
                "NNOOPPM"),

            // 81: 29 drags, up to 5 before a block can leave
            Level("Y Y Y Y R Y B G B B O G7 Y B R B Y6", "Yellow Top 0 4, Orange Bottom 0 2 9, Red Bottom 2 3 15, Green Left 1 4 7, Blue Right 1 3 9",
                "AABBCC.",
                "DAAECCF",
                "DDEEGGG",
                "H.III.G",
                "HJJIKKL",
                "HJJMMKN",
                "OOOMMPN",
                ".OQQPPN"),

            // 82: 31 drags, up to 4 before a block can leave
            Level("O R P B G G10 Y1 B Y G R Y R1 B5 G Y R", "Red Bottom 1 2 5, Purple Bottom 3 1 5, Green Bottom 4 2 10, Orange Left 7 1, Yellow Right 0 3 1, Blue Right 4 4 14",
                ".ABCDD.",
                "EEFFDDG",
                "EEFHHIG",
                "JJKKHI.",
                "JJKKHLM",
                ".NOOLLM",
                "NNOOLPM",
                "NQOOPPP"),

            // 83: 33 drags, up to 4 before a block can leave
            Level("B B B G Y Y R Y P P P Y B O5 Y5 O", "Blue Top 2 4, Orange Bottom 0 3 12, Yellow Left 0 3, Green Left 4 2 12, Purple Right 2 2 9, Red Right 4 2 12",
                "ABCCCD",
                "ABCEDD",
                "AFFE..",
                "GFFEEH",
                "GIJJHH",
                "IIKKLM",
                "..KNNM",
                "OOONNM",
                "OOOPPP"),

            // 84: 32 drags, up to 7 before a block can leave
            Level("G B Y R O R2 R Y10 R Y O R O R O R R2 P", "Green Top 0 1 1, Orange Top 1 3 2, Blue Bottom 0 2 14, Red Left 1 4 2, Purple Right 0 2, Yellow Right 2 3 15",
                "AB.CCDD",
                "BBEECDD",
                "FFFEEDD",
                "GGGHIJJ",
                "GKHHILJ",
                "KKMNNLJ",
                "OOPPNL.",
                "OQQ.RRR"),

            // 85: 29 drags, up to 4 before a block can leave
            Level("G1 G G R P G R O O P5 R P P B R R", "Orange Top 4 1 14, Blue Bottom 0 1, Purple Left 3 4 5, Red Right 1 3 9, Green Right 4 3 1",
                "AA.BB",
                ".CDDD",
                "EFF..",
                "EFGGG",
                "HIJ.K",
                "LJJKK",
                "LLLMM",
                "NOOOM",
                "NPPOM"),

            // 86: 27 drags, up to 4 before a block can leave
            Level("G O4 P7 Y B R G B G Y Y B B R Y4", "Purple Top 4 3 12, Orange Bottom 0 3 7, Yellow Bottom 3 4 8, Green Left 0 2 4, Blue Right 0 4, Red Right 5 3 12",
                "AABBCCC",
                "A.BBDDD",
                "E.FFDDD",
                "E.FGGHH",
                "IJJGGHH",
                "IKK.LMM",
                "NNKKLMM",
                "NNOOOMM"),

            // 87: 30 drags, up to 4 before a block can leave
            Level("P R Y R5 P G2 R P B B Y B R O2 B G1 O", "Yellow Top 0 4 5, Blue Top 4 2 5, Red Bottom 1 3 13, Green Left 2 2, Purple Left 4 4, Orange Right 1 3 5",
                "ABBCDDD",
                "ABECCCD",
                "A.EEEFG",
                "HIIJKLG",
                "HIIKKLG",
                "MMN..LO",
                "MMNPPQO",
                ".NNQQQO"),

            // 88: 27 drags, up to 4 before a block can leave
            Level("R G G R B O P R B B6 B B B P7 Y B G", "Yellow Top 3 2 7, Orange Top 5 2 16, Blue Bottom 3 3, Purple Left 0 2 11, Red Right 2 3 13, Green Right 5 3 7",
                "AABCCDE",
                "AABFFDE",
                "AABFGGE",
                "HHIJGGK",
                "HHLMMMK",
                "LLL...K",
                "N.OOPPQ",
                "NNOOPPQ"),

            // 89: 33 drags, up to 7 before a block can leave
            Level("O Y R Y R6 R6 Y G O Y O6 O G P O P O", "Yellow Top 1 2 2, Green Top 5 2 6, Purple Bottom 3 4, Red Left 4 2 14, Orange Right 4 4 6",
                "ABCDDEE",
                "AACCFEE",
                ".AGGHH.",
                "IIGGHHJ",
                "IIGG.KK",
                "LLLMNKK",
                "OOOPPPQ",
                "OOOPPPQ"),

            // 90: 24 drags, up to 3 before a block can leave
            Level("P B R R O O R4 R R R P P O R5 G Y P7", "Red Top 0 3, Yellow Bottom 0 3 13, Orange Left 0 2 13, Blue Right 1 1 12, Purple Right 2 3 7, Green Right 5 2 7",
                "..AABCC",
                "DDEFFGH",
                "DDI.GGH",
                "JJIIGKK",
                "J.LLMMK",
                "J.LLMMK",
                "NNOOOPQ",
                "NN.OPP."),

            // 91: 26 drags, up to 4 before a block can leave
            Level("O6 P3 B P3 Y G G G P P Y P Y G P R B", "Orange Top 2 2 6, Green Bottom 0 2 12, Red Left 1 2 16, Blue Right 0 1 7, Purple Right 2 4, Yellow Right 7 2 9",
                ".ABBC",
                "AABD.",
                "EADDD",
                "FF.DG",
                "FFHIJ",
                "KKHIL",
                "MNHIL",
                "MOPP.",
                "OOPPQ"),

            // 92: 30 drags, up to 4 before a block can leave
            Level("O B O R9 G R P2 Y Y Y R R P O Y2 R R", "Yellow Bottom 0 3, Green Bottom 5 1 15, Orange Left 1 3 6, Blue Left 5 3 16, Red Right 0 2 9, Purple Right 2 2",
                "AABCCC",
                "AABCD.",
                "AABEDF",
                "GHHEII",
                ".JHEII",
                "KKLMMM",
                "KNLMMM",
                "ONNPP.",
                "OO.PQQ"),

            // 93: 31 drags, up to 5 before a block can leave
            Level("P P Y P Y5 P9 P R G Y G G B G B G Y", "Red Top 2 2 9, Blue Top 4 3 15, Yellow Bottom 1 4 5, Green Right 0 4, Purple Right 5 3 10",
                "AA..BBB",
                "AA.CC.B",
                "DEFGHHI",
                "EEFGGHJ",
                "KKFGLLJ",
                "MKKNOOJ",
                "MMNNNOP",
                "QQQNPPP"),

            // 94: 35 drags, up to 7 before a block can leave
            Level("P3 B B P Y B3 Y O O12 P O R O B P3 B G", "Green Top 0 2 16, Red Top 4 2 2, Purple Bottom 0 3 3, Orange Left 1 4 12, Blue Right 1 3 3, Yellow Right 4 3",
                "ABCCCDE",
                "ABBCFGG",
                "AHBIFGG",
                ".HJIFGG",
                ".HJKKKL",
                "MNNKKKL",
                "M.NNOOO",
                "MPPPQQO"),

            // 95: 28 drags, up to 3 before a block can leave
            Level("Y R R O O R B9 O P G Y9 B P O R R G", "Red Top 0 3, Blue Top 5 2 9, Green Bottom 2 2 15, Purple Left 2 3 13, Orange Left 5 3, Yellow Right 3 2 9",
                "..AABCC",
                "DDAEBCC",
                "FD.EE.G",
                "HHIIJJG",
                "HHIKLLG",
                "MNN..O.",
                "MMNPOOQ",
                "MPPPOQQ"),

            // 96: 27 drags, up to 4 before a block can leave
            Level("P B Y R Y P G G4 G O5 P Y G Y Y G O5", "Blue Top 0 2 15, Orange Bottom 2 2 5, Red Left 0 1 16, Green Left 1 3, Yellow Left 4 4 7, Purple Right 5 3 12",
                "AABBCDD",
                "AAECCFF",
                ".GEEHHF",
                "IG.JJKF",
                ".GLJJKK",
                "M.LLNKO",
                "MPLNNNO",
                "MMQQNOO"),

            // 97: 28 drags, up to 5 before a block can leave
            Level("R O R R O P B8 O Y R O R4 R P5 R R O4", "Blue Top 3 1 16, Red Bottom 0 2, Orange Left 0 2 8, Yellow Left 5 2 13, Purple Right 0 2 14",
                "AABCD",
                "AAEEF",
                "AAEGF",
                ".HHGI",
                "JHKII",
                "JJKLM",
                "J.NLM",
                "OP..M",
                "PPQQQ"),

            // 98: 27 drags, up to 4 before a block can leave
            Level("Y R2 R B13 Y B Y2 R Y R Y B Y O P R G", "Red Top 1 2 2, Blue Bottom 0 3 14, Purple Bottom 4 3, Yellow Left 4 2 2, Green Left 6 1 13, Orange Right 1 3 1",
                "AABBCCD",
                "EF.BGGD",
                "EHH.GGD",
                ".HHIIJJ",
                "KLLIIJJ",
                "MMLNOO.",
                "MMLNOOP",
                "QQQNOOP"),

            // 99: 34 drags, up to 7 before a block can leave
            Level("Y B5 G P O Y Y O P G5 P R P P R", "Yellow Top 3 2 5, Purple Bottom 0 3, Blue Bottom 6 1 10, Orange Left 0 4 13, Red Left 4 3 5, Green Right 3 4 11",
                "AABCCDE",
                "AABCCEE",
                "FFBGHHE",
                "FFIGGJJ",
                "K.ILGJJ",
                "MIILLJJ",
                "MN.LOOO",
                "NNN.OOO"),

            // 100: 35 drags, up to 8 before a block can leave
            Level("R5 R G Y R G G P P1 Y B O R R P G P", "Blue Top 1 2 16, Green Top 3 4 5, Purple Bottom 0 4 1, Yellow Bottom 4 2 14, Orange Right 1 3, Red Right 4 2 5",
                "AABBBCC",
                "AABBBDD",
                "EFFFGGG",
                "HF..GGG",
                "HIJJKKL",
                "HIJJMML",
                "NIOP.ML",
                "NNPPQQQ")
        };

        /// <param name="blocks">
        /// Block A, B, C and so on, each as the first letter of its colour. A number behind it is the ice around the block.
        /// </param>
        /// <param name="gates">Comma separated gates, each as "colour side start length". A fifth part is the ice on the gate.</param>
        /// <param name="rows">Text map of the board, see <see cref="LevelData.FromMap"/>.</param>
        private static LevelData Level(string blocks, string gates, params string[] rows)
        {
            var colors = new Dictionary<char, BlockColor>();
            var ice = new Dictionary<char, int>();
            var letter = 'A';
            foreach (var block in blocks.Split(' '))
            {
                colors[letter] = ParseColor(block[0]);
                if (block.Length > 1)
                    ice[letter] = int.Parse(block.Substring(1));
                letter++;
            }

            return LevelData.FromMap(TimeLimitSeconds, rows, colors, ice, gates.Split(',').Select(ParseGate).ToArray());
        }

        private static BlockColor ParseColor(char initial)
        {
            foreach (BlockColor color in Enum.GetValues(typeof(BlockColor)))
                if (color.ToString()[0] == initial)
                    return color;
            throw new ArgumentException($"No block colour starts with '{initial}'.", nameof(initial));
        }

        private static Gate ParseGate(string text)
        {
            var parts = text.Trim().Split(' ');
            return new Gate(
                (BlockColor)Enum.Parse(typeof(BlockColor), parts[0]),
                (BoardSide)Enum.Parse(typeof(BoardSide), parts[1]),
                int.Parse(parts[2]),
                int.Parse(parts[3]),
                parts.Length > 4 ? int.Parse(parts[4]) : 0);
        }
    }
}
