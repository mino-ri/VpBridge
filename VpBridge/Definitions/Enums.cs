using System.Numerics;

namespace VpBridge;

/// <summary>
/// Virtual Key Codes.
/// OS-independent enumeration of virtual keycodes.
/// </summary>
public enum VirtualKeyCode : short
{
    Back = 1,
    Tab,
    Clear,
    Return,
    Pause,
    Escape,
    Space,
    Next,
    End,
    Home,
    Left,
    Up,
    Right,
    Down,
    PageUp,
    PageDown,
    Select,
    Print,
    Enter,
    Snapshot,
    Insert,
    Delete,
    Help,
    Numpad0,
    Numpad1,
    Numpad2,
    Numpad3,
    Numpad4,
    Numpad5,
    Numpad6,
    Numpad7,
    Numpad8,
    Numpad9,
    Multiply,
    Add,
    Separator,
    Subtract,
    Decimal,
    Divide,
    F1,
    F2,
    F3,
    F4,
    F5,
    F6,
    F7,
    F8,
    F9,
    F10,
    F11,
    F12,
    NumLock,
    Scroll,
    Shift,
    Control,
    Alt,
    Equals,
    ContextMenu,
    MediaPlay,
    MediaStop,
    MediaPrev,
    MediaNext,
    VolumeUp,
    VolumeDown,
    F13,
    F14,
    F15,
    F16,
    F17,
    F18,
    F19,
    F20,
    F21,
    F22,
    F23,
    F24,
    Super,
    FirstCode = Back,
    LastCode = Super,
    FirstAscii = 128
}

[Flags]
public enum Speaker : ulong
{
    None = 0,
    /// <summary>
    /// Left (L)
    /// </summary>
    SpeakerL = 1uL << 0,
    /// <summary>
    /// Right (R)
    /// </summary>
    SpeakerR = 1uL << 1,
    /// <summary>
    /// Center (C)
    /// </summary>
    SpeakerC = 1uL << 2,
    /// <summary>
    /// Subbass (Lfe)
    /// </summary>
    SpeakerLfe = 1uL << 3,
    /// <summary>
    /// Left Surround (Ls)
    /// </summary>
    SpeakerLs = 1uL << 4,
    /// <summary>
    /// Right Surround (Rs)
    /// </summary>
    SpeakerRs = 1uL << 5,
    /// <summary>
    /// Left of Center (Lc) - Front Left Center
    /// </summary>
    SpeakerLc = 1uL << 6,
    /// <summary>
    /// Right of Center (Rc) - Front Right Center
    /// </summary>
    SpeakerRc = 1uL << 7,
    /// <summary>
    /// Surround (S)
    /// </summary>
    SpeakerS = 1uL << 8,
    /// <summary>
    /// Center of Surround (Cs) - Back Center - Surround (S)
    /// </summary>
    SpeakerCs = SpeakerS,
    /// <summary>
    /// Side Left (Sl)
    /// </summary>
    SpeakerSl = 1uL << 9,
    /// <summary>
    /// Side Right (Sr)
    /// </summary>
    SpeakerSr = 1uL << 10,
    /// <summary>
    /// Top Center Over-head, Top Middle (Tc)
    /// </summary>
    SpeakerTc = 1uL << 11,
    /// <summary>
    /// Top Front Left (Tfl)
    /// </summary>
    SpeakerTfl = 1uL << 12,
    /// <summary>
    /// Top Front Center (Tfc)
    /// </summary>
    SpeakerTfc = 1uL << 13,
    /// <summary>
    /// Top Front Right (Tfr)
    /// </summary>
    SpeakerTfr = 1uL << 14,
    /// <summary>
    /// Top Rear/Back Left (Trl)
    /// </summary>
    SpeakerTrl = 1uL << 15,
    /// <summary>
    /// Top Rear/Back Center (Trc)
    /// </summary>
    SpeakerTrc = 1uL << 16,
    /// <summary>
    /// Top Rear/Back Right (Trr)
    /// </summary>
    SpeakerTrr = 1uL << 17,
    /// <summary>
    /// Subbass 2 (Lfe2)
    /// </summary>
    SpeakerLfe2 = 1uL << 18,
    /// <summary>
    /// Mono (M)
    /// </summary>
    SpeakerM = 1uL << 19,
    /// <summary>
    /// Ambisonic ACN 0
    /// </summary>
    SpeakerACN0 = 1uL << 20,
    /// <summary>
    /// Ambisonic ACN 1
    /// </summary>
    SpeakerACN1 = 1uL << 21,
    /// <summary>
    /// Ambisonic ACN 2
    /// </summary>
    SpeakerACN2 = 1uL << 22,
    /// <summary>
    /// Ambisonic ACN 3
    /// </summary>
    SpeakerACN3 = 1uL << 23,
    /// <summary>
    /// Ambisonic ACN 4
    /// </summary>
    SpeakerACN4 = 1uL << 38,
    /// <summary>
    /// Ambisonic ACN 5
    /// </summary>
    SpeakerACN5 = 1uL << 39,
    /// <summary>
    /// Ambisonic ACN 6
    /// </summary>
    SpeakerACN6 = 1uL << 40,
    /// <summary>
    /// Ambisonic ACN 7
    /// </summary>
    SpeakerACN7 = 1uL << 41,
    /// <summary>
    /// Ambisonic ACN 8
    /// </summary>
    SpeakerACN8 = 1uL << 42,
    /// <summary>
    /// Ambisonic ACN 9
    /// </summary>
    SpeakerACN9 = 1uL << 43,
    /// <summary>
    /// Ambisonic ACN 10
    /// </summary>
    SpeakerACN10 = 1uL << 44,
    /// <summary>
    /// Ambisonic ACN 11
    /// </summary>
    SpeakerACN11 = 1uL << 45,
    /// <summary>
    /// Ambisonic ACN 12
    /// </summary>
    SpeakerACN12 = 1uL << 46,
    /// <summary>
    /// Ambisonic ACN 13
    /// </summary>
    SpeakerACN13 = 1uL << 47,
    /// <summary>
    /// Ambisonic ACN 14
    /// </summary>
    SpeakerACN14 = 1uL << 48,
    /// <summary>
    /// Ambisonic ACN 15
    /// </summary>
    SpeakerACN15 = 1uL << 49,
    /// <summary>
    /// Ambisonic ACN 16
    /// </summary>
    SpeakerACN16 = 1uL << 50,
    /// <summary>
    /// Ambisonic ACN 17
    /// </summary>
    SpeakerACN17 = 1uL << 51,
    /// <summary>
    /// Ambisonic ACN 18
    /// </summary>
    SpeakerACN18 = 1uL << 52,
    /// <summary>
    /// Ambisonic ACN 19
    /// </summary>
    SpeakerACN19 = 1uL << 53,
    /// <summary>
    /// Ambisonic ACN 20
    /// </summary>
    SpeakerACN20 = 1uL << 54,
    /// <summary>
    /// Ambisonic ACN 21
    /// </summary>
    SpeakerACN21 = 1uL << 55,
    /// <summary>
    /// Ambisonic ACN 22
    /// </summary>
    SpeakerACN22 = 1uL << 56,
    /// <summary>
    /// Ambisonic ACN 23
    /// </summary>
    SpeakerACN23 = 1uL << 57,
    /// <summary>
    /// Ambisonic ACN 24
    /// </summary>
    SpeakerACN24 = 1uL << 58,
    /// <summary>
    /// Top Side Left (Tsl)
    /// </summary>
    SpeakerTsl = 1uL << 24,
    /// <summary>
    /// Top Side Right (Tsr)
    /// </summary>
    SpeakerTsr = 1uL << 25,
    /// <summary>
    /// Left of Center Surround (Lcs) - Back Left Center
    /// </summary>
    SpeakerLcs = 1uL << 26,
    /// <summary>
    /// Right of Center Surround (Rcs) - Back Right Center
    /// </summary>
    SpeakerRcs = 1uL << 27,
    /// <summary>
    /// Bottom Front Left (Bfl)
    /// </summary>
    SpeakerBfl = 1uL << 28,
    /// <summary>
    /// Bottom Front Center (Bfc)
    /// </summary>
    SpeakerBfc = 1uL << 29,
    /// <summary>
    /// Bottom Front Right (Bfr)
    /// </summary>
    SpeakerBfr = 1uL << 30,
    /// <summary>
    /// Proximity Left (Pl)
    /// </summary>
    SpeakerPl = 1uL << 31,
    /// <summary>
    /// Proximity Right (Pr)
    /// </summary>
    SpeakerPr = 1uL << 32,
    /// <summary>
    /// Bottom Side Left (Bsl)
    /// </summary>
    SpeakerBsl = 1uL << 33,
    /// <summary>
    /// Bottom Side Right (Bsr)
    /// </summary>
    SpeakerBsr = 1uL << 34,
    /// <summary>
    /// Bottom Rear Left (Brl)
    /// </summary>
    SpeakerBrl = 1uL << 35,
    /// <summary>
    /// Bottom Rear Center (Brc)
    /// </summary>
    SpeakerBrc = 1uL << 36,
    /// <summary>
    /// Bottom Rear Right (Brr)
    /// </summary>
    SpeakerBrr = 1uL << 37,
    /// <summary>
    /// Left Wide (Lw)
    /// </summary>
    SpeakerLw = 1uL << 59,
    /// <summary>
    /// Right Wide (Rw)
    /// </summary>
    SpeakerRw = 1uL << 60,
}

[Flags]
public enum SpeakerArrangement : ulong
{
    Empty = 0,
    /// <summary>
    /// Left (L)
    /// </summary>
    SpeakerL = 1uL << 0,
    /// <summary>
    /// Right (R)
    /// </summary>
    SpeakerR = 1uL << 1,
    /// <summary>
    /// Center (C)
    /// </summary>
    SpeakerC = 1uL << 2,
    /// <summary>
    /// Subbass (Lfe)
    /// </summary>
    SpeakerLfe = 1uL << 3,
    /// <summary>
    /// Left Surround (Ls)
    /// </summary>
    SpeakerLs = 1uL << 4,
    /// <summary>
    /// Right Surround (Rs)
    /// </summary>
    SpeakerRs = 1uL << 5,
    /// <summary>
    /// Left of Center (Lc) - Front Left Center
    /// </summary>
    SpeakerLc = 1uL << 6,
    /// <summary>
    /// Right of Center (Rc) - Front Right Center
    /// </summary>
    SpeakerRc = 1uL << 7,
    /// <summary>
    /// Surround (S)
    /// </summary>
    SpeakerS = 1uL << 8,
    /// <summary>
    /// Center of Surround (Cs) - Back Center - Surround (S)
    /// </summary>
    SpeakerCs = SpeakerS,
    /// <summary>
    /// Side Left (Sl)
    /// </summary>
    SpeakerSl = 1uL << 9,
    /// <summary>
    /// Side Right (Sr)
    /// </summary>
    SpeakerSr = 1uL << 10,
    /// <summary>
    /// Top Center Over-head, Top Middle (Tc)
    /// </summary>
    SpeakerTc = 1uL << 11,
    /// <summary>
    /// Top Front Left (Tfl)
    /// </summary>
    SpeakerTfl = 1uL << 12,
    /// <summary>
    /// Top Front Center (Tfc)
    /// </summary>
    SpeakerTfc = 1uL << 13,
    /// <summary>
    /// Top Front Right (Tfr)
    /// </summary>
    SpeakerTfr = 1uL << 14,
    /// <summary>
    /// Top Rear/Back Left (Trl)
    /// </summary>
    SpeakerTrl = 1uL << 15,
    /// <summary>
    /// Top Rear/Back Center (Trc)
    /// </summary>
    SpeakerTrc = 1uL << 16,
    /// <summary>
    /// Top Rear/Back Right (Trr)
    /// </summary>
    SpeakerTrr = 1uL << 17,
    /// <summary>
    /// Subbass 2 (Lfe2)
    /// </summary>
    SpeakerLfe2 = 1uL << 18,
    /// <summary>
    /// Mono (M)
    /// </summary>
    SpeakerM = 1uL << 19,
    /// <summary>
    /// Ambisonic ACN 0
    /// </summary>
    SpeakerACN0 = 1uL << 20,
    /// <summary>
    /// Ambisonic ACN 1
    /// </summary>
    SpeakerACN1 = 1uL << 21,
    /// <summary>
    /// Ambisonic ACN 2
    /// </summary>
    SpeakerACN2 = 1uL << 22,
    /// <summary>
    /// Ambisonic ACN 3
    /// </summary>
    SpeakerACN3 = 1uL << 23,
    /// <summary>
    /// Ambisonic ACN 4
    /// </summary>
    SpeakerACN4 = 1uL << 38,
    /// <summary>
    /// Ambisonic ACN 5
    /// </summary>
    SpeakerACN5 = 1uL << 39,
    /// <summary>
    /// Ambisonic ACN 6
    /// </summary>
    SpeakerACN6 = 1uL << 40,
    /// <summary>
    /// Ambisonic ACN 7
    /// </summary>
    SpeakerACN7 = 1uL << 41,
    /// <summary>
    /// Ambisonic ACN 8
    /// </summary>
    SpeakerACN8 = 1uL << 42,
    /// <summary>
    /// Ambisonic ACN 9
    /// </summary>
    SpeakerACN9 = 1uL << 43,
    /// <summary>
    /// Ambisonic ACN 10
    /// </summary>
    SpeakerACN10 = 1uL << 44,
    /// <summary>
    /// Ambisonic ACN 11
    /// </summary>
    SpeakerACN11 = 1uL << 45,
    /// <summary>
    /// Ambisonic ACN 12
    /// </summary>
    SpeakerACN12 = 1uL << 46,
    /// <summary>
    /// Ambisonic ACN 13
    /// </summary>
    SpeakerACN13 = 1uL << 47,
    /// <summary>
    /// Ambisonic ACN 14
    /// </summary>
    SpeakerACN14 = 1uL << 48,
    /// <summary>
    /// Ambisonic ACN 15
    /// </summary>
    SpeakerACN15 = 1uL << 49,
    /// <summary>
    /// Ambisonic ACN 16
    /// </summary>
    SpeakerACN16 = 1uL << 50,
    /// <summary>
    /// Ambisonic ACN 17
    /// </summary>
    SpeakerACN17 = 1uL << 51,
    /// <summary>
    /// Ambisonic ACN 18
    /// </summary>
    SpeakerACN18 = 1uL << 52,
    /// <summary>
    /// Ambisonic ACN 19
    /// </summary>
    SpeakerACN19 = 1uL << 53,
    /// <summary>
    /// Ambisonic ACN 20
    /// </summary>
    SpeakerACN20 = 1uL << 54,
    /// <summary>
    /// Ambisonic ACN 21
    /// </summary>
    SpeakerACN21 = 1uL << 55,
    /// <summary>
    /// Ambisonic ACN 22
    /// </summary>
    SpeakerACN22 = 1uL << 56,
    /// <summary>
    /// Ambisonic ACN 23
    /// </summary>
    SpeakerACN23 = 1uL << 57,
    /// <summary>
    /// Ambisonic ACN 24
    /// </summary>
    SpeakerACN24 = 1uL << 58,
    /// <summary>
    /// Top Side Left (Tsl)
    /// </summary>
    SpeakerTsl = 1uL << 24,
    /// <summary>
    /// Top Side Right (Tsr)
    /// </summary>
    SpeakerTsr = 1uL << 25,
    /// <summary>
    /// Left of Center Surround (Lcs) - Back Left Center
    /// </summary>
    SpeakerLcs = 1uL << 26,
    /// <summary>
    /// Right of Center Surround (Rcs) - Back Right Center
    /// </summary>
    SpeakerRcs = 1uL << 27,
    /// <summary>
    /// Bottom Front Left (Bfl)
    /// </summary>
    SpeakerBfl = 1uL << 28,
    /// <summary>
    /// Bottom Front Center (Bfc)
    /// </summary>
    SpeakerBfc = 1uL << 29,
    /// <summary>
    /// Bottom Front Right (Bfr)
    /// </summary>
    SpeakerBfr = 1uL << 30,
    /// <summary>
    /// Proximity Left (Pl)
    /// </summary>
    SpeakerPl = 1uL << 31,
    /// <summary>
    /// Proximity Right (Pr)
    /// </summary>
    SpeakerPr = 1uL << 32,
    /// <summary>
    /// Bottom Side Left (Bsl)
    /// </summary>
    SpeakerBsl = 1uL << 33,
    /// <summary>
    /// Bottom Side Right (Bsr)
    /// </summary>
    SpeakerBsr = 1uL << 34,
    /// <summary>
    /// Bottom Rear Left (Brl)
    /// </summary>
    SpeakerBrl = 1uL << 35,
    /// <summary>
    /// Bottom Rear Center (Brc)
    /// </summary>
    SpeakerBrc = 1uL << 36,
    /// <summary>
    /// Bottom Rear Right (Brr)
    /// </summary>
    SpeakerBrr = 1uL << 37,
    /// <summary>
    /// Left Wide (Lw)
    /// </summary>
    SpeakerLw = 1uL << 59,
    /// <summary>
    /// Right Wide (Rw)
    /// </summary>
    SpeakerRw = 1uL << 60,

    SpeakerMono = SpeakerM,
    SpeakerStereo = SpeakerL | SpeakerR,
    SpeakerStereoWide = SpeakerLw | SpeakerRw,
    SpeakerStereoSurround = SpeakerLs | SpeakerRs,
    SpeakerStereoCenter = SpeakerLc | SpeakerRc,
    SpeakerStereoSide = SpeakerSl | SpeakerSr,
    SpeakerStereoCLfe = SpeakerC | SpeakerLfe,
    SpeakerStereoTF = SpeakerTfl | SpeakerTfr,
    SpeakerStereoTS = SpeakerTsl | SpeakerTsr,
    SpeakerStereoTR = SpeakerTrl | SpeakerTrr,
    SpeakerStereoBF = SpeakerBfl | SpeakerBfr,
    SpeakerCineFront = SpeakerL | SpeakerR | SpeakerC | SpeakerLc | SpeakerRc,
    Speaker30Cine = SpeakerL | SpeakerR | SpeakerC,
    Speaker31Cine = Speaker30Cine | SpeakerLfe,
    Speaker30Music = SpeakerL | SpeakerR | SpeakerCs,
    Speaker31Music = Speaker30Music | SpeakerLfe,
    Speaker40Cine = SpeakerL | SpeakerR | SpeakerC | SpeakerCs,
    Speaker41Cine = Speaker40Cine | SpeakerLfe,
    Speaker40Music = SpeakerL | SpeakerR | SpeakerLs | SpeakerRs,
    Speaker41Music = Speaker40Music | SpeakerLfe,
    Speaker50 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs,
    Speaker51 = Speaker50 | SpeakerLfe,
    Speaker60Cine = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerCs,
    Speaker61Cine = Speaker60Cine | SpeakerLfe,
    Speaker60Music = SpeakerL | SpeakerR | SpeakerLs | SpeakerRs | SpeakerSl | SpeakerSr,
    Speaker61Music = Speaker60Music | SpeakerLfe,
    Speaker70Cine = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerLc | SpeakerRc,
    Speaker71Cine = Speaker70Cine | SpeakerLfe,
    Speaker71CineFullFront = Speaker71Cine,
    Speaker70Music = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerSl | SpeakerSr,
    Speaker71Music = Speaker70Music | SpeakerLfe,
    Speaker71CineFullRear = SpeakerL | SpeakerR | SpeakerC | SpeakerLfe | SpeakerLs | SpeakerRs | SpeakerLcs | SpeakerRcs,
    Speaker71CineSideFill = Speaker71Music,
    Speaker71Proximity = SpeakerL | SpeakerR | SpeakerC | SpeakerLfe | SpeakerLs | SpeakerRs | SpeakerPl | SpeakerPr,
    Speaker80Cine = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerLc | SpeakerRc | SpeakerCs,
    Speaker81Cine = Speaker80Cine | SpeakerLfe,
    Speaker80Music = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerCs | SpeakerSl | SpeakerSr,
    Speaker81Music = Speaker80Music | SpeakerLfe,
    Speaker90Cine = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerLc | SpeakerRc | SpeakerSl | SpeakerSr,
    Speaker91Cine = Speaker90Cine | SpeakerLfe,
    Speaker100Cine = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerLc | SpeakerRc | SpeakerCs | SpeakerSl | SpeakerSr,
    Speaker101Cine = Speaker100Cine | SpeakerLfe,
    SpeakerAmbi1stOrderACN = SpeakerACN0 | SpeakerACN1 | SpeakerACN2 | SpeakerACN3,
    SpeakerAmbi2cdOrderACN = SpeakerAmbi1stOrderACN | SpeakerACN4 | SpeakerACN5 | SpeakerACN6 | SpeakerACN7 | SpeakerACN8,
    SpeakerAmbi3rdOrderACN = SpeakerAmbi2cdOrderACN | SpeakerACN9 | SpeakerACN10 | SpeakerACN11 | SpeakerACN12 | SpeakerACN13 | SpeakerACN14 | SpeakerACN15,
    SpeakerAmbi4thOrderACN = SpeakerAmbi3rdOrderACN | SpeakerACN16 | SpeakerACN17 | SpeakerACN18 | SpeakerACN19 | SpeakerACN20 | SpeakerACN21 | SpeakerACN22 | SpeakerACN23 | SpeakerACN24,
    SpeakerAmbi5thOrderACN = 0x000FFFFFFFFF,
    SpeakerAmbi6thOrderACN = 0x0001FFFFFFFFFFFF,
    SpeakerAmbi7thOrderACN = 0xFFFFFFFFFFFFFFFF,
    Speaker80Cube = SpeakerL | SpeakerR | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr,
    Speaker40_4 = Speaker80Cube,
    Speaker71CineTopCenter = SpeakerL | SpeakerR | SpeakerC | SpeakerLfe | SpeakerLs | SpeakerRs | SpeakerCs | SpeakerTc,
    Speaker71CineCenterHigh = SpeakerL | SpeakerR | SpeakerC | SpeakerLfe | SpeakerLs | SpeakerRs | SpeakerCs | SpeakerTfc,
    Speaker70CineFrontHigh = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfr,
    Speaker70MPEG3D = Speaker70CineFrontHigh,
    Speaker50_2 = Speaker70CineFrontHigh,
    Speaker71CineFrontHigh = Speaker70CineFrontHigh | SpeakerLfe,
    Speaker71MPEG3D = Speaker71CineFrontHigh,
    Speaker51_2 = Speaker71CineFrontHigh,
    Speaker70CineSideHigh = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTsl | SpeakerTsr,
    Speaker50_2_TS = Speaker70CineSideHigh,
    Speaker71CineSideHigh = Speaker70CineSideHigh | SpeakerLfe,
    Speaker51_2_TS = Speaker71CineSideHigh,
    Speaker81MPEG3D = SpeakerL | SpeakerR | SpeakerLfe | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerBfc,
    Speaker41_4_1 = Speaker81MPEG3D,
    Speaker90 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr,
    Speaker50_4 = Speaker90,
    Speaker91 = Speaker90 | SpeakerLfe,
    Speaker51_4 = Speaker91,
    Speaker50_4_1 = Speaker50_4 | SpeakerBfc,
    Speaker51_4_1 = Speaker50_4_1 | SpeakerLfe,
    Speaker70_2 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerSl | SpeakerSr | SpeakerTsl | SpeakerTsr,
    Speaker71_2 = Speaker70_2 | SpeakerLfe,
    Speaker91Atmos = Speaker71_2,
    Speaker70_2_TF = Speaker70Music | SpeakerTfl | SpeakerTfr,
    Speaker71_2_TF = Speaker70_2_TF | SpeakerLfe,
    Speaker70_3 = Speaker70_2_TF | SpeakerTrc,
    Speaker72_3 = Speaker70_3 | SpeakerLfe | SpeakerLfe2,
    Speaker70_4 = Speaker70_2_TF | SpeakerTrl | SpeakerTrr,
    Speaker71_4 = Speaker70_4 | SpeakerLfe,
    Speaker111MPEG3D = Speaker71_4,
    Speaker70_6 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerSl | SpeakerSr | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerTsl | SpeakerTsr,
    Speaker71_6 = Speaker70_6 | SpeakerLfe,
    Speaker90_4 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerLc | SpeakerRc | SpeakerSl | SpeakerSr | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr,
    Speaker91_4 = Speaker90_4 | SpeakerLfe,
    Speaker90_6 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerLc | SpeakerRc | SpeakerSl | SpeakerSr | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerTsl | SpeakerTsr,
    Speaker91_6 = Speaker90_6 | SpeakerLfe,
    Speaker90_4_W = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerLw | SpeakerRw | SpeakerSl | SpeakerSr | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr,
    Speaker91_4_W = Speaker90_4_W | SpeakerLfe,
    Speaker90_6_W = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerLw | SpeakerRw | SpeakerSl | SpeakerSr | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerTsl | SpeakerTsr,
    Speaker91_6_W = Speaker90_6_W | SpeakerLfe,
    Speaker100 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTc | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr,
    Speaker50_5 = Speaker100,
    Speaker101 = Speaker50_5 | SpeakerLfe,
    Speaker101MPEG3D = Speaker101,
    Speaker51_5 = Speaker101,
    Speaker102 = SpeakerL | SpeakerR | SpeakerC | SpeakerLfe | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerLfe2,
    Speaker52_5 = Speaker102,
    Speaker110 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTc | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerTrl | SpeakerTrr,
    Speaker50_6 = Speaker110,
    Speaker111 = Speaker110 | SpeakerLfe,
    Speaker51_6 = Speaker111,
    Speaker122 = SpeakerL | SpeakerR | SpeakerC | SpeakerLfe | SpeakerLs | SpeakerRs | SpeakerLc | SpeakerRc | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerLfe2,
    Speaker72_5 = Speaker122,
    Speaker130 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerSl | SpeakerSr | SpeakerTc | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerTrl | SpeakerTrr,
    Speaker131 = Speaker130 | SpeakerLfe,
    Speaker140 = SpeakerL | SpeakerR | SpeakerLs | SpeakerRs | SpeakerSl | SpeakerSr | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerBfl | SpeakerBfr | SpeakerBrl | SpeakerBrr,
    Speaker60_4_4 = Speaker140,
    Speaker220 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerLc | SpeakerRc | SpeakerCs | SpeakerSl | SpeakerSr | SpeakerTc | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerTrl | SpeakerTrc | SpeakerTrr | SpeakerTsl | SpeakerTsr | SpeakerBfl | SpeakerBfc | SpeakerBfr,
    Speaker100_9_3 = Speaker220,
    Speaker222 = SpeakerL | SpeakerR | SpeakerC | SpeakerLfe | SpeakerLs | SpeakerRs | SpeakerLc | SpeakerRc | SpeakerCs | SpeakerSl | SpeakerSr | SpeakerTc | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerTrl | SpeakerTrc | SpeakerTrr | SpeakerLfe2 | SpeakerTsl | SpeakerTsr | SpeakerBfl | SpeakerBfc | SpeakerBfr,
    Speaker102_9_3 = Speaker222,
    Speaker50_5_3 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerBfl | SpeakerBfc | SpeakerBfr,
    Speaker51_5_3 = Speaker50_5_3 | SpeakerLfe,
    Speaker50_2_2 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTsl | SpeakerTsr | SpeakerBfl | SpeakerBfr,
    Speaker50_4_2 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerBfl | SpeakerBfr,
    Speaker70_4_2 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerSl | SpeakerSr | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerBfl | SpeakerBfr,
    Speaker50_5_Sony = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerTrl | SpeakerTrr,
    Speaker40_2_2 = SpeakerC | SpeakerSl | SpeakerSr | SpeakerCs | SpeakerTsl | SpeakerTsr | SpeakerBsl | SpeakerBsr,
    Speaker40_4_2 = SpeakerL | SpeakerR | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerBfl | SpeakerBfr,
    Speaker50_3_2 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerBfl | SpeakerBfr,
    Speaker30_5_2 = SpeakerL | SpeakerR | SpeakerC | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerBfl | SpeakerBfr,
    Speaker40_4_4 = SpeakerL | SpeakerR | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerBfl | SpeakerBfr | SpeakerBrl | SpeakerBrr,
    Speaker50_4_4 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerBfl | SpeakerBfr | SpeakerBrl | SpeakerBrr,
}

[Flags]
public enum ContextMenuItemFlags : int
{
    /// <summary>
    /// Item is a separator
    /// </summary>
    IsSeparator = 1 << 0,
    /// <summary>
    /// Item is disabled
    /// </summary>
    IsDisabled = 1 << 1,
    /// <summary>
    /// Item is checked
    /// </summary>
    IsChecked = 1 << 2,
    /// <summary>
    /// Item is a group start (like sub folder)
    /// </summary>
    IsGroupStart = 1 << 3 | IsDisabled,
    /// <summary>
    /// Item is a group end
    /// </summary>
    IsGroupEnd = 1 << 4 | IsSeparator,	
}

public static class SpeakerArrangementExtensions
{
    public static int GetChannelCount(this SpeakerArrangement speakerArrangement)
    {
        return BitOperations.PopCount((ulong)speakerArrangement);
    }
}
