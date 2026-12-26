using System;
using System.Collections.Generic;
using System.Linq;

namespace BlockJam.Core
{
    /// <summary>
    /// The fixed levels. They get harder towards the end, but every fifth one is a break and the one before
    /// it is a hard one. Each comment gives the level number and the drags of a solution, counting one drag
    /// as moving a block anywhere it can reach. In the trickier levels it also tells how many drags it takes
    /// at the most demanding moment to let the next block leave.
    /// </summary>
    public static class StaticLevels
    {
        public static IReadOnlyList<LevelData> CreateAll() => new[]
        {
            // 1: 3 drags
            Level(120, "Y P G", "Purple Top 0 2, Green Bottom 2 2, Yellow Right 2 2",
                "..BB",
                "A...",
                "A...",
                "..C.",
                ".CC."),

            // 2: 4 drags
            Level(120, "B Y R B", "Yellow Bottom 1 1, Red Bottom 2 2, Blue Right 3 2",
                "AA..",
                "AA..",
                "....",
                "BC..",
                ".CDD"),

            // 3: 5 drags
            Level(120, "B O O P P", "Orange Left 2 2, Blue Right 0 1, Purple Right 3 2",
                "A...",
                ".BCC",
                "..CC",
                "D..E",
                "D..."),

            // 4: 8 drags
            Level(120, "B B P O R O", "Purple Top 0 2, Red Left 2 3, Orange Right 0 3, Blue Right 3 2",
                ".A...",
                "AA.BC",
                "..D.E",
                "FFDEE",
                "FF..E"),

            // 5: 7 drags
            Level(120, "R B G G O R", "Blue Top 3 2, Green Bottom 3 2, Orange Right 0 2, Red Right 2 3",
                "..AA.",
                "BBAA.",
                "C..DE",
                "CC..F",
                "C..FF"),

            // 6: 16 drags, up to 2 before a block can leave
            Level(120, "O O Y R O R P O P R R O", "Purple Top 1 1 9, Yellow Bottom 0 2 9, Red Bottom 2 2, Orange Right 0 3",
                "ABCCD",
                "BBCEF",
                "GH.FF",
                "HHIJK",
                "H.LJJ"),

            // 7: 18 drags, up to 2 before a block can leave
            Level(120, "G B O O O R B R G G B G", "Blue Top 2 1, Red Bottom 2 1 6, Green Bottom 3 2 6, Orange Left 3 2",
                ".ABCD",
                "EEECF",
                "GHIJF",
                "GHKJJ",
                "GLKJ."),

            // 8: 21 drags, up to 2 before a block can leave
            Level(120, "R R B P R R R O B B P P P R", "Red Top 0 3, Blue Bottom 1 2 11, Orange Bottom 3 1 10, Purple Right 0 2",
                "ABBC.",
                "ADCCE",
                "A.FFE",
                "GHFIJ",
                "GKLIM",
                "NNNIM"),

            // 9: 21 drags, up to 3 before a block can leave
            Level(120, "B Y Y R R B P Y R B P B R P", "Yellow Top 1 2, Red Bottom 3 2 7, Blue Left 2 2, Purple Right 1 2 7",
                "ABCDD",
                "EECFF",
                "EECGH",
                ".IIGJ",
                "KK.LL",
                "KMNLL"),

            // 10: 25 drags, up to 3 before a block can leave
            Level(120, "P R Y B B Y R R5 Y P R O P O R R", "Blue Top 0 1 9, Orange Top 2 3 11, Purple Bottom 3 2 13, Red Left 1 3, Yellow Right 0 2",
                "ABCDEF",
                "GBHIJF",
                "GKKKJJ",
                "GLMKJ.",
                "NNNOOP"),

            // 11: 26 drags, up to 4 before a block can leave
            Level(120, "R P R B Y R P Y Y O Y P O3 P O O", "Red Top 0 3 8, Orange Bottom 1 2, Purple Left 0 1, Yellow Left 1 2 12, Blue Right 1 2 11",
                "ABCDD",
                "EFFDD",
                "EGGGH",
                "IIJKL",
                "MMNKK",
                "MMOP."),

            // 12: 25 drags, up to 3 before a block can leave
            Level(120, "P R B R Y R B R P B R3 Y B O O", "Orange Top 2 2 13, Yellow Bottom 1 1 7, Blue Bottom 2 1 9, Purple Left 5 1, Red Right 3 3",
                "AAABC",
                "DEFBG",
                "DEFHH",
                ".IJKH",
                ".LJKK",
                "MNOOK"),

            // 13: 25 drags, up to 3 before a block can leave
            Level(120, "O G G O B R G6 G G P G P O O O G", "Purple Top 0 2, Orange Bottom 3 1 11, Red Bottom 4 1 10, Blue Left 1 2 9, Green Right 2 2",
                "ABCDE",
                "FCCGE",
                "FHHHI",
                "FJHKK",
                "LLMNO",
                "LLPP."),

            // 14: 33 drags, up to 5 before a block can leave
            Level(120, "R G8 Y Y G G Y P G P R B Y R P G Y", "Green Top 1 2 8, Red Top 3 3 13, Yellow Bottom 3 3 3, Purple Left 0 2, Blue Left 5 1 13",
                "AAAB.C",
                "DAEFFG",
                "DHHFIG",
                "JJHKKL",
                "JJMMKN",
                "OOPQNN"),

            // 15: 25 drags, up to 2 before a block can leave
            Level(120, "G B B Y R R P P B R P2 Y R P R P", "Green Top 4 1 10, Purple Bottom 3 2, Red Left 1 4, Blue Right 2 2 11, Yellow Right 4 2 14",
                "ABBCCD",
                "EEFCCG",
                "HEFIIG",
                ".JFIIG",
                "KJLM.N",
                "OJLPPN"),

            // 16: 31 drags, up to 5 before a block can leave
            Level(120, "B B G R G2 O O P R G R O G P B B B G", "Green Top 2 4, Blue Bottom 1 2, Orange Left 2 1 15, Red Right 1 4 10, Purple Right 5 1 13",
                "AABCCC",
                "AABBD.",
                "EFGHDI",
                "JKLLMM",
                "NKOPMQ",
                "RKOPPQ"),

            // 17: 34 drags, up to 4 before a block can leave
            Level(120, "Y O Y R R O Y O O Y11 O O R P R P P R", "Purple Bottom 0 2 15, Orange Left 0 2 5, Yellow Left 3 2 11, Red Right 3 3",
                "A.BCCD",
                "AAECCD",
                "FFEGHI",
                "JKLGHM",
                "NNLLOM",
                "NNPPQR"),

            // 18: 33 drags, up to 5 before a block can leave
            Level(120, "R G G P G Y G R Y G G O Y O2 O O P P", "Red Top 2 2 13, Green Top 4 2 4, Orange Bottom 1 1, Purple Left 1 3 15, Yellow Right 3 3 4",
                "ABCCDD",
                "EE.FDG",
                "EEHFDI",
                "JHHKLM",
                "JJHNMM",
                "OP.QRM"),

            // 19: 37 drags, up to 6 before a block can leave
            Level(180, "R G G Y Y R Y8 R G R Y G O Y Y P Y O", "Purple Top 0 3 17, Yellow Top 3 2 8, Green Bottom 2 1 4, Red Left 3 3, Orange Right 2 3 15",
                "AABCD.",
                "EEFCDG",
                "HIFJDK",
                "HIFLMN",
                "OIPPMQ",
                "OPPRRQ"),

            // 20: 26 drags, up to 3 before a block can leave
            Level(120, "O O B B G B6 O P B B B B Y B G B O", "Yellow Top 2 1 16, Blue Bottom 4 2, Orange Left 5 1 9, Green Right 3 2 14, Purple Right 5 1 13",
                "AABCDE",
                "FGGHDI",
                "FFJJD.",
                ".KKJLM",
                "NNOOLM",
                "NPPOQM"),

            // 21: 34 drags, up to 5 before a block can leave
            Level(120, "O R R14 R P O Y R O O Y O R O O O Y Y10 P", "Red Top 4 2 14, Purple Bottom 0 2 8, Orange Left 0 2, Yellow Right 2 3 10",
                "AB.CCD",
                "EFFGDD",
                "HIFGJD",
                "KII.LM",
                "KNOOPM",
                "QQRRSS"),

            // 22: 35 drags, up to 4 before a block can leave
            Level(120, "G G B G B B O R Y B B B G O Y B G R10 B", "Orange Top 0 3 10, Red Top 4 1 10, Green Bottom 1 2 10, Yellow Left 2 3, Blue Right 0 4",
                "ABCDEF",
                "AGGGEH",
                "IJJKEL",
                "IJMMNL",
                "IIOPQQ",
                ".OOPRS"),

            // 23: 33 drags, up to 4 before a block can leave
            Level(120, "G G O R B G G R R P G4 B G B P P R R", "Green Top 1 1, Blue Top 4 1 11, Red Bottom 3 2 6, Purple Right 1 2 15, Orange Right 3 2 14",
                "ABCCDE",
                "AFCDDG",
                ".FHIDJ",
                "KFLIMN",
                "KOPPQN",
                "OOPPRN"),

            // 24: 42 drags, up to 5 before a block can leave
            Level(180, "B3 P B P Y Y R R R Y B B B O B O O O", "Blue Top 3 2 3, Yellow Bottom 3 1 9, Purple Bottom 4 2 16, Orange Right 1 1 12, Red Right 2 2",
                "A.BBCD",
                "AAEBFD",
                "AGEHFI",
                "JKKLFI",
                "J.MNNO",
                "JPQQRO"),

            // 25: 23 drags, up to 2 before a block can leave
            Level(120, "G B O G O B O B Y5 B B Y O B B O O", "Yellow Bottom 2 2 9, Blue Left 1 3 2, Green Left 5 3, Orange Right 2 3 11",
                "A.BBC",
                "ADE.F",
                "ADGGF",
                "HDIGG",
                "HJIIK",
                "HJILM",
                "NOPQM",
                "NOPQM"),

            // 26: 32 drags, up to 4 before a block can leave
            Level(120, "O R B G R R P R P P B R B G3 B R B G G", "Red Top 0 2 12, Purple Top 3 2, Orange Bottom 1 4 12, Blue Left 0 2 7, Green Left 2 3",
                "AAABC.",
                "DEFFCG",
                "DDFHIG",
                "DJJKLM",
                "NOPQQQ",
                "NORRSS"),

            // 27: 35 drags, up to 6 before a block can leave
            Level(120, "G R P O R B B G O O G B P7 O B G B G P", "Orange Top 3 2 15, Blue Bottom 4 2 7, Green Left 0 3, Red Left 3 3 5, Purple Right 1 1 12",
                "ABBBCD",
                "EEE.DD",
                "FEGHIJ",
                "KLMHIN",
                "KOOPIQ",
                "KO.RRS"),

            // 28: 32 drags, up to 5 before a block can leave
            Level(120, "O Y B B B B B P G B B B B B B G B G6", "Yellow Top 1 1 17, Green Bottom 0 2 13, Blue Left 1 3, Orange Left 4 1 16, Purple Right 2 2",
                "AABCCD",
                "EFGCCD",
                "HHIJJK",
                "HHILMM",
                "NNLLOM",
                "P.LQRM"),

            // 29: 43 drags, up to 8 before a block can leave
            Level(180, "P Y R P P Y P7 R Y Y R R P P Y O3 O Y Y", "Purple Bottom 3 2 13, Orange Left 1 2 7, Red Right 1 1 9, Yellow Right 3 3",
                ".ABCDD",
                "AAEFDD",
                "GHIFJJ",
                "KLMMNO",
                "PQMMRO",
                "PPSSOO"),

            // 30: 25 drags, up to 3 before a block can leave
            Level(120, "R G6 G R O P B R P P G R G B G G P", "Orange Top 0 1 8, Red Top 1 1 13, Green Bottom 2 2, Purple Left 2 2 9, Blue Right 2 3",
                "ABBCCD",
                ".EFCGG",
                "HIFJ.G",
                "HKKJJG",
                "LMMNOP",
                "LMQQOO"),

            // 31: 33 drags, up to 5 before a block can leave
            Level(120, "P O G8 G P O8 P O B R O B P R O B R R B", "Purple Top 1 4 8, Red Bottom 0 3 4, Blue Left 0 2, Orange Left 2 2 8, Green Right 2 1 8",
                "ABBCD",
                "AEBFG",
                "EEEHG",
                "IJJJG",
                "KLLJM",
                "KNLOO",
                "PPQOO",
                "RR.SS"),

            // 32: 35 drags, up to 5 before a block can leave
            Level(120, "B Y B B O8 O Y R O R B P Y P R Y O R O", "Red Top 0 2 15, Blue Top 3 2, Orange Left 3 3 10, Yellow Right 3 2, Purple Right 5 1 8",
                "ABBCCD",
                "EFFFGH",
                "EEIJGH",
                "EKL.MH",
                "NOOPPQ",
                "ROOSPQ"),

            // 33: 33 drags, up to 4 before a block can leave
            Level(120, "B B O O4 B G P O O P G O G G O B P10 G", "Blue Top 3 2, Green Left 4 2 10, Orange Right 0 3, Purple Right 4 2 15",
                "A.BCDE",
                "AFFDDG",
                "FFHHDG",
                "I.JKKL",
                "MMJNOO",
                "PQQROO"),

            // 34: 42 drags, up to 5 before a block can leave
            Level(180, "Y Y P O R B Y Y Y Y O R O R B7 B B O P", "Orange Top 0 2 3, Purple Top 3 1 11, Red Top 5 1, Blue Bottom 3 2 7, Yellow Left 3 3 13",
                "AB.CDE",
                "AFGGHE",
                "AIGJJE",
                "KILMNO",
                "KPPMQQ",
                "KKPRQS"),

            // 35: 26 drags, up to 3 before a block can leave
            Level(120, "Y15 P P Y R Y B B B B B R P O G P B G", "Purple Top 0 3 6, Yellow Top 3 3 15, Orange Bottom 0 1 12, Red Bottom 3 1 10, Green Left 2 1 13, Blue Right 0 2",
                "ABCDEF",
                "BBCDEF",
                "BGCHFF",
                "IIIHJK",
                "LM.NOO",
                "LMPN.Q",
                "LMRQQQ"),

            // 36: 34 drags, up to 4 before a block can leave
            Level(120, "Y Y O Y B Y Y R B B B P Y B B Y Y Y P9 G", "Blue Top 2 4, Green Bottom 3 3 15, Purple Left 0 2 16, Yellow Left 3 2, Orange Left 6 1 19, Red Right 1 2 16",
                "AABCDE",
                "AA.FFF",
                "GHHIJF",
                "GHKKLM",
                "NNNLLO",
                "PQ.RSS",
                "PTTTSS"),

            // 37: 36 drags, up to 5 before a block can leave
            Level(120, "B B B G Y P B G R G P B B6 B B B R R7 R B", "Yellow Top 0 2 16, Green Bottom 0 1 16, Blue Bottom 3 2, Red Left 3 1 12, Purple Left 6 2",
                ".ABCD",
                "EFGCC",
                "EEGGH",
                "EIIGH",
                "JKLMM",
                "JKLNO",
                "JPQNO",
                "RPSST"),

            // 38: 35 drags, up to 4 before a block can leave
            Level(120, "P G7 O O O B7 Y P O Y R R P O G G O B R O", "Yellow Top 0 1 10, Green Bottom 5 1 7, Red Left 0 1 17, Purple Left 3 3 12, Orange Right 0 3, Blue Right 3 3 15",
                "ABCCDEF",
                "AGCCHIF",
                "JGK.HHF",
                "LMMNOPQ",
                "RRMNSTT",
                "RRMNNTT"),

            // 39: 48 drags, up to 8 before a block can leave
            Level(180, "Y P Y G Y Y O Y P Y G R P B8 P G R B8 B P", "Blue Top 1 2 8, Orange Top 4 2 19, Red Bottom 2 3, Purple Left 2 3 11, Yellow Left 5 2 2, Green Right 3 3 16",
                "AABBCC",
                "DDB.CC",
                "DEFFGH",
                "IJKLGG",
                ".MKKNO",
                "PMKQRO",
                "SMQQQT"),

            // 40: 26 drags, up to 3 before a block can leave
            Level(120, "G G B R G R B G B G Y B B G B R7 P O", "Green Top 0 3, Red Bottom 0 3 7, Yellow Left 3 2 17, Purple Left 5 2 16, Orange Right 2 1, Blue Right 3 2 7",
                "AABBBC",
                "DEFFFC",
                "GGHIIJ",
                "GGKKLM",
                "N.KKLO",
                "NPPQQ.",
                "NPPQQR"),

            // 41: 36 drags, up to 5 before a block can leave
            Level(120, "R B B O1 B R R B G G G B5 G P B5 R B B B R", "Orange Top 5 1, Green Bottom 1 3 16, Blue Left 3 3, Purple Right 0 2 10, Red Right 2 3 11",
                "ABCCD.",
                "EEECDF",
                "EGHIDF",
                "GGJIKL",
                "MMNKKK",
                "MMNOPP",
                "QQRRST"),

            // 42: 34 drags, up to 5 before a block can leave
            Level(120, "R B B P B3 Y5 O R B P R Y G R Y5 Y Y Y Y G", "Blue Top 4 2, Green Bottom 3 1 16, Orange Left 2 1 4, Purple Left 3 2 18, Yellow Right 1 1 5, Red Right 3 2 5",
                "AAABCD",
                "EFGBCD",
                "HHIIC.",
                "JHIIKK",
                "JLLLMK",
                "NN.OPP",
                "NQRRST"),

            // 43: 36 drags, up to 5 before a block can leave
            Level(120, "B O12 B P P R4 Y O Y B Y G Y G Y Y R Y Y B", "Purple Top 3 1, Orange Top 4 1 18, Blue Bottom 3 1 12, Yellow Left 0 2, Green Left 3 3 16, Red Right 4 2 10",
                "ABCDE",
                "FFFDE",
                "FGGHE",
                "IJKKL",
                "MJKKL",
                "NJOPL",
                ".QORS",
                "TRRRS"),

            // 44: 44 drags, up to 6 before a block can leave
            Level(180, "B B B P Y O G4 B Y P G O B Y B B R B G P12", "Blue Top 2 2, Green Top 4 2 8, Purple Bottom 4 1 17, Orange Left 1 2 15, Yellow Left 5 2 12, Red Right 5 2 11",
                "AABCDE",
                "AABCEE",
                "AAFFGG",
                "HIJKGL",
                "MNJOPL",
                "QQOORS",
                "QQT.RS"),

            // 45: 28 drags, up to 2 before a block can leave
            Level(120, "P G R8 P Y P G G B P G R B R R G Y G", "Yellow Bottom 1 3, Red Bottom 4 3 12, Blue Left 0 2 16, Purple Left 4 2 8, Green Right 1 2",
                "AABBCCC",
                "DDEBCFG",
                "HIEJKGG",
                "LIIJK.M",
                "LNNOOPP",
                "L.QQRRR"),

            // 46: 35 drags, up to 6 before a block can leave
            Level(120, "O R R O O G G O5 O5 G R O O B P B Y Y B8 B", "Orange Top 2 2 5, Yellow Bottom 1 2, Green Bottom 4 2 12, Blue Left 2 2 16, Red Left 6 1 2, Purple Right 5 2 12",
                "ABCDDE",
                "FGHDDI",
                "JGGKKI",
                "JGLLMM",
                "J.LNNM",
                "OOLPNN",
                "OQQRRS",
                "TQQRRS"),

            // 47: 34 drags, up to 4 before a block can leave
            Level(120, "B B Y G G B O10 G P P B5 Y B G B R G B Y", "Purple Top 0 2 16, Orange Top 2 1 18, Red Bottom 1 2 15, Blue Left 4 3, Yellow Right 1 1, Green Right 3 4 10",
                "ABCDEE",
                "AFGDHI",
                "AFDDJJ",
                "KFLMJJ",
                "NOPPQQ",
                "NRPPQQ",
                "RR.SSS"),

            // 48: 36 drags, up to 5 before a block can leave
            Level(120, "B Y B P Y B B B R R P G R Y G9 B R9 P P O", "Blue Top 0 2, Green Top 2 1 9, Purple Top 3 2 12, Yellow Left 3 3 6, Orange Right 0 1 11, Red Right 5 1 12",
                "AABCDD",
                "E.FFDG",
                "E.FFHI",
                "JKLMMM",
                "KKNNOP",
                "KQQRRS",
                "TTTRRS"),

            // 49: 46 drags, up to 7 before a block can leave
            Level(180, "O B8 P P B P P P R R Y P O B16 R R B P5 P R", "Red Top 0 3 11, Yellow Bottom 3 1 8, Orange Left 4 1 8, Blue Right 2 2 16, Purple Right 4 2",
                "ABBCD",
                "EFFGD",
                "EFFHH",
                "IJJJK",
                "IIJLM",
                "NOOPP",
                "QRPPS",
                "QTTT."),

            // 50: 29 drags, up to 4 before a block can leave
            Level(120, "Y G2 G R Y R Y R R O Y R B O P P4 Y O", "Blue Top 4 2 17, Orange Bottom 0 2 14, Yellow Bottom 3 2 7, Purple Left 2 2 7, Red Left 4 2, Green Right 4 3",
                "ABBB.C",
                "DEBFGC",
                "HHIIIJ",
                "HKLIJJ",
                ".MNNOJ",
                "PPNNQQ",
                "PPRRQQ"),

            // 51: 36 drags, up to 6 before a block can leave
            Level(120, "P B P G4 G P G R6 G R O O P G R G Y Y P R", "Red Top 0 1 7, Blue Top 2 2 6, Purple Top 4 2 11, Yellow Bottom 2 2 18, Orange Left 2 3 11, Green Right 5 1",
                "ABBCDE",
                "ABFCGG",
                "ABHCIJ",
                "KLHMMN",
                "OLPM.Q",
                "OLRMQQ",
                "SSRT.Q"),

            // 52: 33 drags, up to 4 before a block can leave
            Level(120, "B14 G Y B R Y Y B P3 P2 R Y P R O Y Y Y Y B", "Yellow Bottom 0 3, Red Bottom 3 1 11, Purple Bottom 4 2, Green Left 0 1 19, Orange Left 3 1 14, Blue Left 4 2 14",
                "AABCCDE",
                "AFGGCHE",
                ".GGIJJK",
                "LMMINJK",
                "OMPIQJK",
                "RRSSQQT"),

            // 53: 33 drags, up to 4 before a block can leave
            Level(120, "G G B15 O O O B8 G B B R8 R G B R G Y Y R R", "Green Top 2 3, Blue Bottom 4 2 15, Orange Left 5 2 5, Red Right 0 2 8, Yellow Right 4 1 13",
                "AAABBC",
                "DEFFBC",
                "GHFFIJ",
                "G.KLLL",
                "GGKKMN",
                "OOPQQN",
                "OORRST"),

            // 54: 48 drags, up to 6 before a block can leave
            Level(180, "G6 G G G B P B G Y R R G4 G R P O13 G R P B", "Red Top 1 2 9, Purple Bottom 1 2 17, Orange Bottom 3 3 16, Blue Left 1 3 9, Yellow Left 5 1 8, Green Right 5 2",
                "AABCCD",
                "AAEEEF",
                "GHIJ..",
                "GHKLLL",
                "GMKNNL",
                "OPPPQR",
                "OPPPSR",
                "OTTTSS"),

            // 55: 26 drags, up to 2 before a block can leave
            Level(120, "B G O B Y P O O B Y R B R R R5 O P R", "Blue Top 2 1, Yellow Bottom 1 2 13, Green Bottom 3 1 15, Purple Left 2 2 16, Red Right 0 3 8, Orange Right 4 3",
                "ABCCD",
                "EFFGH",
                "E.FIH",
                "EJJIH",
                "KKJIL",
                "KKJMN",
                "OPMMN",
                "QQMR."),

            // 56: 34 drags, up to 4 before a block can leave
            Level(120, "R R B O G Y G Y13 B P O R O R7 O Y B O P G", "Blue Top 0 2 10, Purple Top 3 1, Red Left 1 3 10, Green Left 4 2 7, Orange Right 1 4, Yellow Right 6 2 17",
                "ABBCD",
                "AEECD",
                "FEGHD",
                "FIJK.",
                "LIMMM",
                "LINOO",
                "LLNPQ",
                "RRSPQ",
                "RRTQQ"),

            // 57: 36 drags, up to 5 before a block can leave
            Level(120, "B B6 R G P G6 P R B B Y G G B R Y P R P B", "Yellow Top 1 1 10, Red Top 2 3, Purple Bottom 4 2 12, Green Left 4 2 12, Blue Right 2 2",
                "AAB.CC",
                "AADEFG",
                "HHIIFG",
                "JJIIKG",
                "LLMMNO",
                "PQ.RSO",
                "QQTRSS"),

            // 58: 37 drags, up to 6 before a block can leave
            Level(180, "P O7 P O Y B Y Y R G R10 Y B P Y G Y O4 Y R", "Yellow Bottom 0 2, Green Bottom 5 1 10, Orange Left 5 1 7, Purple Left 6 1 10, Blue Right 0 3 18, Red Right 5 1 10",
                "ABBBCC",
                "DDE.FF",
                "GGEHIF",
                "GJEHKF",
                "LMMNOP",
                "QQRSSP",
                "QQTSSP"),

            // 59: 48 drags, up to 6 before a block can leave
            Level(180, "B R R R O Y R B R Y P O6 Y R Y O B Y6 G10 O", "Red Top 0 3, Blue Top 4 2 16, Purple Bottom 1 1 15, Orange Left 1 2 6, Yellow Right 0 3 10, Green Right 5 1 19",
                "AABCDEE",
                "AFGGHHI",
                "FFJKHHL",
                ".FMKNOL",
                "PPQKRRR",
                "PPSSTTT"),

            // 60: 30 drags, up to 3 before a block can leave
            Level(120, "O O R Y O O O G G Y Y Y G G12 B P O O G", "Yellow Top 3 3 7, Green Bottom 2 2 12, Blue Left 1 1 17, Orange Left 4 3, Red Right 2 2 11, Purple Right 5 2 18",
                "AA.BBB",
                "AACDDD",
                "ECCCFG",
                "E.HHIJ",
                "KLHHIJ",
                "MMNOPP",
                "QQRPPS"),

            // 61: 36 drags, up to 4 before a block can leave
            Level(120, "R10 R B P O B8 B G B B R G B B B O G P P R G", "Red Top 1 1 13, Green Bottom 2 2 17, Blue Left 1 2, Orange Left 3 3, Purple Right 2 2 10",
                "ABCDD",
                "EBCFD",
                "EGGHH",
                "EGIJH",
                "KLMNO",
                "PPMNQ",
                "PRS.T",
                "RRRUT"),

            // 62: 35 drags, up to 4 before a block can leave
            Level(120, "Y Y G14 O Y Y Y G B Y O Y P B P Y3 R R G18 Y P", "Yellow Top 0 3 3, Red Bottom 0 3 16, Blue Left 2 2 12, Orange Left 5 2 14, Purple Right 2 1, Green Right 7 1 18",
                "ABCDDD",
                "BBEDFG",
                "HHEIIG",
                "JJEKKG",
                "JJLKK.",
                "JJMMNO",
                "PPQRST",
                "PPURRR"),

            // 63: 36 drags, up to 6 before a block can leave
            Level(120, "Y R O Y O O P R3 R P P G G3 R B R3 B G G G P", "Orange Top 3 2, Blue Top 5 1 15, Yellow Bottom 3 1 13, Red Left 2 1 3, Green Left 3 2 3, Purple Right 1 3 17",
                ".ABCDE",
                "FFGHIE",
                "JKLLMM",
                "JNLLOM",
                ".PPPOQ",
                "RRSSOQ",
                "TTSSUQ"),

            // 64: 53 drags, up to 7 before a block can leave
            Level(180, "O O G G Y O O6 Y R G P Y6 G Y Y R O B G Y R O", "Red Top 0 3 13, Purple Top 3 1 5, Blue Bottom 0 3 6, Orange Left 2 3 13, Yellow Right 2 2 6, Green Right 4 3",
                "ABCCDE",
                "AFGHDI",
                "AFHHDI",
                "JJKLMN",
                "OPQRRR",
                "OP.STT",
                "UUUVTT"),

            // 65: 30 drags, up to 2 before a block can leave
            Level(120, "G O O R G10 O O G O R O O P Y Y Y G P P", "Green Top 0 2 10, Red Top 2 1 17, Purple Bottom 2 3, Yellow Left 2 3 14, Orange Right 2 3 3",
                "ABBCD",
                "ECCCD",
                "EEFGD",
                "HEFFI",
                "H.JII",
                "KLLMI",
                "LLNMO",
                "PNNQ.",
                "RNSSS"),

            // 66: 35 drags, up to 5 before a block can leave
            Level(120, "G G R R G Y P B R3 O G R P R G B R Y13 R Y", "Green Top 0 3, Yellow Bottom 0 1 15, Blue Bottom 2 1 13, Red Left 1 3, Purple Right 2 2 18, Orange Right 5 1 12",
                "A.BCDEE",
                "FBBCGEE",
                "FHBCIEE",
                ".HIIIJJ",
                "KHLMNOP",
                "QRLMSOT"),

            // 67: 35 drags, up to 4 before a block can leave
            Level(120, "O G9 G G G Y9 R G R B P P O B B B R R P P P", "Green Top 2 2 13, Blue Bottom 1 2, Red Left 0 3 9, Yellow Left 3 3 13, Orange Right 1 2 19, Purple Right 3 1",
                "ABCDD",
                "EECFD",
                "EEFFG",
                "EEHFI",
                "JKKLI",
                "MMNOI",
                "MPP.Q",
                "RPSTU"),

            // 68: 36 drags, up to 6 before a block can leave
            Level(120, "O8 O O R R R R O Y Y G R G R8 G R G P B G G", "Yellow Top 1 1 19, Red Bottom 1 2 8, Blue Bottom 3 2 7, Green Bottom 5 1, Orange Left 3 3 15, Purple Right 2 1 6",
                "ABCDD.",
                "ACCEFF",
                "GGCHIJ",
                "GGHHHJ",
                "KLLHMJ",
                "NLOPMQ",
                "RSSTMU"),

            // 69: 48 drags, up to 7 before a block can leave
            Level(180, "G G R P B G P B R G B G R8 P B G R Y Y G6 B B", "Green Top 0 3 8, Yellow Bottom 0 1 6, Purple Bottom 1 2 19, Blue Right 3 2, Red Right 5 2 8",
                "ABCCDE",
                ".FF.GH",
                "IJJKGL",
                "MMMKLL",
                "MNNOOP",
                "QQROOS",
                "TTTUVV"),

            // 70: 30 drags, up to 2 before a block can leave
            Level(120, "B R P Y9 R B R P3 R G B P P R P O P5 B R", "Red Top 2 3, Blue Bottom 0 2 14, Yellow Bottom 4 1 18, Green Bottom 5 1 12, Purple Left 2 3, Orange Right 1 3 13",
                "ABBCC.",
                "ADEEFG",
                "ADEEF.",
                "HIIJFK",
                "LMIJNK",
                "LOIPNQ",
                "LOPPRR",
                "SSSPRR"),

            // 71: 36 drags, up to 6 before a block can leave
            Level(120, "G7 G G B17 Y Y O G O O G G B G B P R G G G Y8", "Green Top 0 3, Yellow Top 5 1 13, Red Bottom 0 1 13, Blue Left 0 1 17, Purple Left 1 2 17, Orange Right 2 3",
                "ABBCDE",
                "ABFGGE",
                "HII.JJ",
                "KIILJM",
                "NNNLJO",
                "PQRLSS",
                "PRRRTU"),

            // 72: 37 drags, up to 5 before a block can leave
            Level(180, "B R B Y Y G B5 O Y Y R5 Y5 P R5 G Y G O P Y B", "Blue Bottom 0 1 5, Purple Bottom 4 2, Green Left 0 2, Red Left 3 2 5, Orange Right 0 2 5, Yellow Right 3 2 14",
                "AB.C.D",
                "BBBCED",
                "FFGHEI",
                "JFKLLI",
                "JJMMLN",
                "OOOPQR",
                "OSTUQR"),

            // 73: 35 drags, up to 5 before a block can leave
            Level(120, "O O3 O R R R6 O R P4 B O O R O P Y P P4 B Y", "Blue Bottom 1 2 18, Purple Left 0 3, Orange Left 4 2 6, Red Right 0 3 13, Yellow Right 3 1",
                "ABCDE",
                "FFGDE",
                "HFFDE",
                "IIJJK",
                "ILLLK",
                "IMMMN",
                ".OPQQ",
                "RRRST"),

            // 74: 53 drags, up to 7 before a block can leave
            Level(180, "G3 G R O P G Y Y3 G O B Y P Y P O B R G G Y3 B", "Red Top 0 3 17, Green Bottom 0 1 8, Purple Bottom 2 2 14, Yellow Left 3 3 3, Blue Right 3 1, Orange Right 4 2 19",
                "ABCDE",
                "A.FGE",
                "AHFGI",
                "HHFJK",
                "LLMMN",
                "LLMMO",
                "LLPPQ",
                "RRRST",
                "UURVT"),

            // 75: 27 drags, up to 3 before a block can leave
            Level(120, "R R Y11 R B B R7 P P2 Y G O B Y O Y B Y B", "Green Top 2 1 18, Purple Bottom 2 1 5, Red Bottom 3 2 7, Orange Left 3 3 11, Yellow Right 0 3 11, Blue Right 4 3",
                "ABCDEF",
                "ABGHEF",
                "A.IJJF",
                "KLLJJM",
                "NOPPQQ",
                "NOPPRS",
                ".OPPRS"),

            // 76: 36 drags, up to 4 before a block can leave
            Level(120, "O R O G R16 O G Y4 B R Y O Y O O O O P P P O", "Orange Top 0 3 4, Red Top 3 2 16, Purple Bottom 0 3, Blue Bottom 3 2, Green Left 2 2 19, Yellow Right 4 3 4",
                "ABCDDD",
                "EBFDDD",
                ".GFFHI",
                "JJKLMN",
                "OOKPMQ",
                "RSSSMQ",
                "RRTUUU"),

            // 77: 38 drags, up to 4 before a block can leave
            Level(180, "G7 B7 B Y Y O B4 O Y Y Y O G Y P G10 Y G P G P", "Orange Left 0 2 18, Blue Left 3 3 7, Purple Right 0 2 15, Yellow Right 2 2, Green Right 5 2 10",
                "ABCDDE",
                "FBGDDH",
                "IJGKKH",
                "ILLMMN",
                "OPL.QQ",
                "RPSTTT",
                "RSSUUT"),

            // 78: 36 drags, up to 5 before a block can leave
            Level(120, "Y O Y5 O B5 O Y G G Y Y O Y O G G14 O R B P P", "Yellow Top 0 3, Orange Top 3 2, Red Bottom 0 2 16, Green Bottom 2 3 17, Blue Left 7 1 12, Purple Right 3 3 14",
                "AABCDE",
                "FGBHDI",
                "JJBKDI",
                "LLMNOI",
                ".MMMPQ",
                "RRMPPP",
                "RRSTU.",
                "RRTTUU"),

            // 79: 49 drags, up to 8 before a block can leave
            Level(180, "Y B17 R Y O R Y P O P11 O R B G O R R O Y3 O R Y", "Red Bottom 1 2 11, Purple Bottom 3 1 17, Green Bottom 4 1 17, Yellow Right 0 2 6, Orange Right 2 1, Blue Right 5 1 17",
                "AABCC",
                "DDECC",
                "FGG.H",
                "FFGII",
                "FJKLM",
                "NOPQR",
                "STUVV",
                "SSUVV"),

            // 80: 28 drags, up to 2 before a block can leave
            Level(120, "Y3 G7 B B O R G Y G P O5 G O O G O O R O", "Green Top 2 3 7, Orange Bottom 1 3, Purple Bottom 4 1 14, Yellow Bottom 5 1 7, Blue Left 1 3 15, Red Right 3 2 15",
                ".ABBCDD",
                "EAFFGGD",
                "EHFFGGD",
                "IIJKLLL",
                "IMNOPL.",
                "QQNRPSS",
                "QNNRPSS"),

            // 81: 38 drags, up to 4 before a block can leave
            Level(180, "O O7 R B B B Y G B Y R G B Y B3 O B R18 O G G", "Yellow Top 1 2 7, Orange Top 3 2 10, Blue Top 5 2, Green Right 2 3 14, Red Right 5 2 18",
                "AABCDDE",
                "AAFGGDE",
                "HIIGJJK",
                "LLIMNOO",
                "LLPMNQR",
                "SSPTUQR",
                "SS.TUU."),

            // 82: 37 drags, up to 4 before a block can leave
            Level(180, "P7 R10 B B Y R B G P Y P B4 O P13 B B O O Y Y R", "Blue Top 0 4 7, Yellow Bottom 1 2, Red Left 0 1 17, Purple Left 2 2 13, Green Right 0 1 17, Orange Right 2 2",
                "AAABCCC",
                "DAEFGHH",
                "DIEGGGJ",
                ".KKLLMM",
                "NKKLOMM",
                "PQQQORR",
                "PPSTTUR"),

            // 83: 38 drags, up to 5 before a block can leave
            Level(180, "B Y3 R G Y5 Y Y P B Y Y Y O Y P O Y B G13 B9 R", "Green Top 0 2 13, Orange Top 2 1 19, Red Top 3 2 17, Purple Bottom 1 3 13, Blue Left 0 3 9, Yellow Left 3 3",
                "ABBCC",
                "D.EEF",
                "DGHEF",
                "DHHHI",
                "JKKKL",
                "MNKOO",
                "PQRSS",
                "PQRSS",
                "TQRUU"),

            // 84: 55 drags, up to 7 before a block can leave
            Level(180, "P5 R G O P P P B G Y B P P Y Y Y R B P B P7 O", "Purple Top 1 2, Green Top 3 2 8, Orange Bottom 0 3 10, Blue Left 4 3 18, Yellow Right 2 3 14, Red Right 5 2 10",
                "ABCCDD.",
                "AACCDDE",
                "A.FGHHI",
                "JKLLMNN",
                "OPLLQNN",
                "ORSTQUV",
                "RRRTVVV"),

            // 85: 28 drags, up to 3 before a block can leave
            Level(120, "R B G G12 B3 Y P Y R R G P R R P G R Y B", "Yellow Top 0 3 9, Green Top 3 2 12, Red Bottom 0 2, Blue Bottom 3 2 6, Purple Left 4 2 16",
                "ABCCD",
                "AEFGD",
                "A.FGD",
                "HHFFI",
                "HHJKK",
                ".LJKK",
                "MLNOP",
                "MMQRS"),

            // 86: 35 drags, up to 6 before a block can leave
            Level(120, "Y G8 R B Y11 B G Y B3 O B O G B G8 P B B B O G", "Green Top 0 3 14, Yellow Top 3 3 11, Purple Bottom 1 1 20, Blue Bottom 4 2, Orange Right 0 3 8, Red Right 6 1 19",
                "AABBCD",
                "AEBBFD",
                "EEGHHD",
                "IIJJKK",
                "LLMJNK",
                "OMMPQR",
                "O.MSTR",
                "OUUUTR"),

            // 87: 36 drags, up to 4 before a block can leave
            Level(120, "O R P R P O Y G G R R Y P O R4 R5 B G R B P", "Red Top 1 3, Yellow Bottom 2 1 11, Orange Bottom 3 2 15, Green Left 0 3 18, Blue Right 1 2 11, Purple Right 4 3",
                "ABCC.DE",
                "AFGCHHE",
                "IFJJKLM",
                "INNOPQQ",
                "RNOOOQQ",
                "RRSOTTT",
                "R.UUTTT"),

            // 88: 37 drags, up to 4 before a block can leave
            Level(180, "Y G G G3 Y O Y Y Y Y Y Y Y Y B B Y Y R R P9", "Green Top 0 2, Orange Bottom 0 1 20, Red Bottom 4 3 17, Purple Left 0 1 19, Yellow Left 3 3, Blue Right 5 1 15",
                "ABCCDDE",
                "FBGHHDE",
                "FIGJKEE",
                "FIILKKM",
                "NNOPQQQ",
                "NNRRQS.",
                "TTTRRUU"),

            // 89: 53 drags, up to 7 before a block can leave
            Level(180, "O G9 Y5 R O B12 R Y G G R R B R Y B12 O R G Y Y Y", "Orange Top 3 2 19, Yellow Bottom 3 2, Blue Bottom 5 1 16, Red Left 1 2 6, Green Right 3 2 12",
                "AABBCDD",
                "AEFGGHD",
                "IIF.JKK",
                "IILLJKM",
                "NNLLOPM",
                "QNRSOTT",
                "QURRVTT"),

            // 90: 27 drags, up to 2 before a block can leave
            Level(120, "P O O P Y R G B8 Y G R R R Y O Y G5 Y R", "Blue Top 1 1 13, Orange Top 2 3 16, Green Bottom 6 1 5, Yellow Left 1 3, Purple Left 4 3 14, Red Right 3 3 8",
                "AABBCDD",
                "AEBCCCF",
                "AEE.CGH",
                "IIJKLGM",
                "INNKKOO",
                "INPKQRR",
                ".PPPQSS"),

            // 91: 35 drags, up to 6 before a block can leave
            Level(120, "O G Y O5 P O B Y G P B Y O O B P B B O8 R O8", "Red Bottom 0 2 20, Orange Bottom 2 2 8, Yellow Left 2 3, Purple Left 7 1 15, Blue Right 1 2, Green Right 5 1 15",
                "ABCDD",
                "AACEF",
                "GHCIF",
                "GJKFF",
                "LKKMN",
                "OOPQQ",
                "OORR.",
                "STRUU"),

            // 92: 39 drags, up to 6 before a block can leave
            Level(180, "B9 P G G G Y Y15 R Y O Y14 R Y R O P P P R Y15 R", "Blue Top 2 1 14, Green Top 3 2 11, Orange Bottom 1 1 9, Red Bottom 3 2, Yellow Right 4 2 15, Purple Right 6 3 5",
                "ABCCD",
                "EFCCD",
                "EEGHD",
                "IIG.J",
                "IKKLJ",
                "MMNLO",
                "MPQLL",
                "RPQSS",
                "TQQUS"),

            // 93: 36 drags, up to 6 before a block can leave
            Level(120, "B B R B B G R8 B P B G Y8 B7 Y B G Y G Y G Y", "Blue Top 3 1, Purple Bottom 0 3 20, Yellow Left 2 3 13, Green Left 5 2 8, Red Right 1 1 18",
                "ABCDEFG",
                "ABHDEFI",
                ".BJKIII",
                "LLMNNN.",
                "LOPPNQQ",
                "LRRRQQS",
                "TTTUUUS"),

            // 94: 54 drags, up to 7 before a block can leave
            Level(180, "O G G O G G B G G4 G Y R Y Y7 G P B R P R R P", "Blue Top 1 2 15, Orange Top 3 2 15, Green Bottom 0 2 4, Red Bottom 2 1, Yellow Right 4 2 12, Purple Right 6 2 19",
                "AABCDE",
                "FBBCEE",
                "GHIIJE",
                "GHIKJ.",
                "GHIKLM",
                "NOOPLM",
                "QQPPRS",
                "QQTUVV"),

            // 95: 28 drags, up to 2 before a block can leave
            Level(120, "B Y B B R O O O Y12 O G R O R P R G O R", "Yellow Top 2 3 12, Red Bottom 1 2 6, Purple Bottom 4 2 6, Green Left 5 2 17, Blue Right 1 2 14, Orange Right 3 2",
                "ABCDEEF",
                "BBBDEGG",
                "HBIIEJJ",
                "KLLMNJJ",
                "OMMMN..",
                "PPQQRRS",
                "PPQQRRS"),

            // 96: 36 drags, up to 6 before a block can leave
            Level(120, "B B B9 Y O Y Y R R B Y G G Y R R G O G5 P13 P9", "Purple Top 1 2 19, Yellow Top 5 2, Blue Bottom 1 3 9, Green Left 1 1 9, Orange Left 2 2 17, Red Left 4 3 5",
                "AAABCDD",
                "EFFBBDG",
                "HIFJJKG",
                "HILMKKN",
                "HOPPQNN",
                "OOPPRST",
                "..URRRT"),

            // 97: 36 drags, up to 4 before a block can leave
            Level(120, "G G Y Y G R G8 P G R G R B B16 B Y B G G Y3 G", "Yellow Top 1 2, Blue Bottom 0 1 16, Green Bottom 1 3, Red Left 4 2 13, Purple Right 2 1 16",
                "ABCCD",
                "AEFFF",
                "AGHIF",
                "JKLLM",
                "JNLLM",
                "OPQRR",
                "OSQTR",
                ".UUUR"),

            // 98: 35 drags, up to 5 before a block can leave
            Level(120, "Y G G Y Y P O R R B16 G P P G Y O10 P O P O Y", "Yellow Top 0 3, Blue Bottom 3 1 20, Green Bottom 5 2 10, Red Left 5 2 14, Orange Right 0 3 16, Purple Right 4 3",
                "AAABBCD",
                "EEFFFGG",
                "HHFFFIG",
                "HJKLLMM",
                "NOPQL.M",
                "RRPQSST",
                "RRPQUST"),

            // 99: 54 drags, up to 8 before a block can leave
            Level(180, "P B4 P O P Y B B R P P G P Y R P O R7 R R B12 B", "Red Top 0 2 7, Green Top 4 3 21, Orange Bottom 0 3 17, Blue Left 0 2 12, Purple Left 5 1, Yellow Right 2 3 17",
                "ABBCDDD",
                "EBFFGHI",
                "JKFFLHI",
                "MMNLL.O",
                ".NNNPQO",
                "RSNTQQQ",
                "RSUUUQV"),

            // 100: 53 drags, up to 9 before a block can leave
            Level(180, "P O14 P G B Y P G G10 B P G P B P R G O R R R P", "Blue Top 2 3 7, Green Bottom 1 3 14, Orange Bottom 5 2 14, Purple Left 0 3, Yellow Right 2 2 21, Red Right 6 1 10",
                "ABCDDEE",
                "FFFGDHI",
                "FFFGJJJ",
                "KKLLJJJ",
                "MM.NOPQ",
                "RROOOSS",
                "RRTTUUV")
        };

        /// <param name="seconds">Two minutes, or three when the solution takes more than 36 drags.</param>
        /// <param name="blocks">
        /// Block A, B, C and so on, each as the first letter of its colour. A number behind it is the ice around the block.
        /// </param>
        /// <param name="gates">Comma separated gates, each as "colour side start length". A fifth part is the ice on the gate.</param>
        /// <param name="rows">Text map of the board, see <see cref="LevelData.FromMap"/>.</param>
        private static LevelData Level(int seconds, string blocks, string gates, params string[] rows)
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

            return LevelData.FromMap(seconds, rows, colors, ice, gates.Split(',').Select(ParseGate).ToArray());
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
