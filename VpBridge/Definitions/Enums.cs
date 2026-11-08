using System.Numerics;

namespace VpBridge;

/// <summary>
/// Virtual Key Codes.
/// OS-independent enumeration of virtual keycodes.
/// </summary>
public enum VirtualKeyCode : short
{
    /// <summary>
    /// Backspace key.
    /// </summary>
    Back = 1,
    /// <summary>
    /// Tab key.
    /// </summary>
    Tab,
    /// <summary>
    /// Clear key.
    /// </summary>
    Clear,
    /// <summary>
    /// Return key.
    /// </summary>
    Return,
    /// <summary>
    /// Pause key.
    /// </summary>
    Pause,
    /// <summary>
    /// Escape key.
    /// </summary>
    Escape,
    /// <summary>
    /// Space key.
    /// </summary>
    Space,
    /// <summary>
    /// Next key.
    /// </summary>
    Next,
    /// <summary>
    /// End key.
    /// </summary>
    End,
    /// <summary>
    /// Home key.
    /// </summary>
    Home,
    /// <summary>
    /// Left arrow key.
    /// </summary>
    Left,
    /// <summary>
    /// Up arrow key.
    /// </summary>
    Up,
    /// <summary>
    /// Right arrow key.
    /// </summary>
    Right,
    /// <summary>
    /// Down arrow key.
    /// </summary>
    Down,
    /// <summary>
    /// Page Up key.
    /// </summary>
    PageUp,
    /// <summary>
    /// Page Down key.
    /// </summary>
    PageDown,
    /// <summary>
    /// Select key.
    /// </summary>
    Select,
    /// <summary>
    /// Print key.
    /// </summary>
    Print,
    /// <summary>
    /// Enter key.
    /// </summary>
    Enter,
    /// <summary>
    /// Print Screen (snapshot) key.
    /// </summary>
    Snapshot,
    /// <summary>
    /// Insert key.
    /// </summary>
    Insert,
    /// <summary>
    /// Delete key.
    /// </summary>
    Delete,
    /// <summary>
    /// Help key.
    /// </summary>
    Help,
    /// <summary>
    /// Numeric keypad 0 key.
    /// </summary>
    Numpad0,
    /// <summary>
    /// Numeric keypad 1 key.
    /// </summary>
    Numpad1,
    /// <summary>
    /// Numeric keypad 2 key.
    /// </summary>
    Numpad2,
    /// <summary>
    /// Numeric keypad 3 key.
    /// </summary>
    Numpad3,
    /// <summary>
    /// Numeric keypad 4 key.
    /// </summary>
    Numpad4,
    /// <summary>
    /// Numeric keypad 5 key.
    /// </summary>
    Numpad5,
    /// <summary>
    /// Numeric keypad 6 key.
    /// </summary>
    Numpad6,
    /// <summary>
    /// Numeric keypad 7 key.
    /// </summary>
    Numpad7,
    /// <summary>
    /// Numeric keypad 8 key.
    /// </summary>
    Numpad8,
    /// <summary>
    /// Numeric keypad 9 key.
    /// </summary>
    Numpad9,
    /// <summary>
    /// Numeric keypad multiply key.
    /// </summary>
    Multiply,
    /// <summary>
    /// Numeric keypad add key.
    /// </summary>
    Add,
    /// <summary>
    /// Numeric keypad separator key.
    /// </summary>
    Separator,
    /// <summary>
    /// Numeric keypad subtract key.
    /// </summary>
    Subtract,
    /// <summary>
    /// Numeric keypad decimal key.
    /// </summary>
    Decimal,
    /// <summary>
    /// Numeric keypad divide key.
    /// </summary>
    Divide,
    /// <summary>
    /// F1 key.
    /// </summary>
    F1,
    /// <summary>
    /// F2 key.
    /// </summary>
    F2,
    /// <summary>
    /// F3 key.
    /// </summary>
    F3,
    /// <summary>
    /// F4 key.
    /// </summary>
    F4,
    /// <summary>
    /// F5 key.
    /// </summary>
    F5,
    /// <summary>
    /// F6 key.
    /// </summary>
    F6,
    /// <summary>
    /// F7 key.
    /// </summary>
    F7,
    /// <summary>
    /// F8 key.
    /// </summary>
    F8,
    /// <summary>
    /// F9 key.
    /// </summary>
    F9,
    /// <summary>
    /// F10 key.
    /// </summary>
    F10,
    /// <summary>
    /// F11 key.
    /// </summary>
    F11,
    /// <summary>
    /// F12 key.
    /// </summary>
    F12,
    /// <summary>
    /// Num Lock key.
    /// </summary>
    NumLock,
    /// <summary>
    /// Scroll Lock key.
    /// </summary>
    Scroll,
    /// <summary>
    /// Shift key.
    /// </summary>
    Shift,
    /// <summary>
    /// Control key.
    /// </summary>
    Control,
    /// <summary>
    /// Alt key.
    /// </summary>
    Alt,
    /// <summary>
    /// Equals key.
    /// </summary>
    Equals,
    /// <summary>
    /// Context menu key.
    /// </summary>
    ContextMenu,
    /// <summary>
    /// Media play key.
    /// </summary>
    MediaPlay,
    /// <summary>
    /// Media stop key.
    /// </summary>
    MediaStop,
    /// <summary>
    /// Media previous track key.
    /// </summary>
    MediaPrev,
    /// <summary>
    /// Media next track key.
    /// </summary>
    MediaNext,
    /// <summary>
    /// Volume up key.
    /// </summary>
    VolumeUp,
    /// <summary>
    /// Volume down key.
    /// </summary>
    VolumeDown,
    /// <summary>
    /// F13 key.
    /// </summary>
    F13,
    /// <summary>
    /// F14 key.
    /// </summary>
    F14,
    /// <summary>
    /// F15 key.
    /// </summary>
    F15,
    /// <summary>
    /// F16 key.
    /// </summary>
    F16,
    /// <summary>
    /// F17 key.
    /// </summary>
    F17,
    /// <summary>
    /// F18 key.
    /// </summary>
    F18,
    /// <summary>
    /// F19 key.
    /// </summary>
    F19,
    /// <summary>
    /// F20 key.
    /// </summary>
    F20,
    /// <summary>
    /// F21 key.
    /// </summary>
    F21,
    /// <summary>
    /// F22 key.
    /// </summary>
    F22,
    /// <summary>
    /// F23 key.
    /// </summary>
    F23,
    /// <summary>
    /// F24 key.
    /// </summary>
    F24,
    /// <summary>
    /// Super key (Windows key or Command key).
    /// </summary>
    Super,
    /// <summary>
    /// The first virtual key code.
    /// </summary>
    FirstCode = Back,
    /// <summary>
    /// The last virtual key code.
    /// </summary>
    LastCode = Super,
    /// <summary>
    /// The offset of ASCII-based key codes. A value of <c>FirstAscii + c</c> represents the ASCII character <c>c</c>.
    /// </summary>
    FirstAscii = 128
}

/// <summary>
/// Specifies a speaker position. Each speaker is represented by a single bit.
/// </summary>
[Flags]
public enum Speaker : ulong
{
    /// <summary>
    /// No speakers.
    /// </summary>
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

/// <summary>
/// Specifies a speaker arrangement as a combination of <see cref="Speaker"/> bits.
/// </summary>
[Flags]
public enum SpeakerArrangement : ulong
{
    /// <summary>
    /// No speakers.
    /// </summary>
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

    /// <summary>
    /// M. Same as <see cref="SpeakerM"/>.
    /// </summary>
    SpeakerMono = SpeakerM,
    /// <summary>
    /// L R.
    /// </summary>
    SpeakerStereo = SpeakerL | SpeakerR,
    /// <summary>
    /// Lw Rw.
    /// </summary>
    SpeakerStereoWide = SpeakerLw | SpeakerRw,
    /// <summary>
    /// Ls Rs.
    /// </summary>
    SpeakerStereoSurround = SpeakerLs | SpeakerRs,
    /// <summary>
    /// Lc Rc.
    /// </summary>
    SpeakerStereoCenter = SpeakerLc | SpeakerRc,
    /// <summary>
    /// Sl Sr.
    /// </summary>
    SpeakerStereoSide = SpeakerSl | SpeakerSr,
    /// <summary>
    /// C Lfe.
    /// </summary>
    SpeakerStereoCLfe = SpeakerC | SpeakerLfe,
    /// <summary>
    /// Tfl Tfr.
    /// </summary>
    SpeakerStereoTF = SpeakerTfl | SpeakerTfr,
    /// <summary>
    /// Tsl Tsr.
    /// </summary>
    SpeakerStereoTS = SpeakerTsl | SpeakerTsr,
    /// <summary>
    /// Trl Trr.
    /// </summary>
    SpeakerStereoTR = SpeakerTrl | SpeakerTrr,
    /// <summary>
    /// Bfl Bfr.
    /// </summary>
    SpeakerStereoBF = SpeakerBfl | SpeakerBfr,
    /// <summary>
    /// L R C Lc Rc.
    /// </summary>
    SpeakerCineFront = SpeakerL | SpeakerR | SpeakerC | SpeakerLc | SpeakerRc,
    /// <summary>
    /// L R C.
    /// </summary>
    Speaker30Cine = SpeakerL | SpeakerR | SpeakerC,
    /// <summary>
    /// L R C Lfe.
    /// </summary>
    Speaker31Cine = Speaker30Cine | SpeakerLfe,
    /// <summary>
    /// L R S.
    /// </summary>
    Speaker30Music = SpeakerL | SpeakerR | SpeakerCs,
    /// <summary>
    /// L R Lfe S.
    /// </summary>
    Speaker31Music = Speaker30Music | SpeakerLfe,
    /// <summary>
    /// L R C S.
    /// </summary>
    Speaker40Cine = SpeakerL | SpeakerR | SpeakerC | SpeakerCs,
    /// <summary>
    /// L R C Lfe S.
    /// </summary>
    Speaker41Cine = Speaker40Cine | SpeakerLfe,
    /// <summary>
    /// L R Ls Rs.
    /// </summary>
    Speaker40Music = SpeakerL | SpeakerR | SpeakerLs | SpeakerRs,
    /// <summary>
    /// L R Lfe Ls Rs.
    /// </summary>
    Speaker41Music = Speaker40Music | SpeakerLfe,
    /// <summary>
    /// L R C Ls Rs.
    /// </summary>
    Speaker50 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs,
    /// <summary>
    /// L R C Lfe Ls Rs.
    /// </summary>
    Speaker51 = Speaker50 | SpeakerLfe,
    /// <summary>
    /// L R C Ls Rs S.
    /// </summary>
    Speaker60Cine = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerCs,
    /// <summary>
    /// L R C Lfe Ls Rs S.
    /// </summary>
    Speaker61Cine = Speaker60Cine | SpeakerLfe,
    /// <summary>
    /// L R Ls Rs Sl Sr.
    /// </summary>
    Speaker60Music = SpeakerL | SpeakerR | SpeakerLs | SpeakerRs | SpeakerSl | SpeakerSr,
    /// <summary>
    /// L R Lfe Ls Rs Sl Sr.
    /// </summary>
    Speaker61Music = Speaker60Music | SpeakerLfe,
    /// <summary>
    /// L R C Ls Rs Lc Rc.
    /// </summary>
    Speaker70Cine = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerLc | SpeakerRc,
    /// <summary>
    /// L R C Lfe Ls Rs Lc Rc.
    /// </summary>
    Speaker71Cine = Speaker70Cine | SpeakerLfe,
    /// <summary>
    /// L R C Lfe Ls Rs Lc Rc. Same as <see cref="Speaker71Cine"/>.
    /// </summary>
    Speaker71CineFullFront = Speaker71Cine,
    /// <summary>
    /// L R C Ls Rs Sl Sr.
    /// </summary>
    Speaker70Music = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerSl | SpeakerSr,
    /// <summary>
    /// L R C Lfe Ls Rs Sl Sr.
    /// </summary>
    Speaker71Music = Speaker70Music | SpeakerLfe,
    /// <summary>
    /// L R C Lfe Ls Rs Lcs Rcs.
    /// </summary>
    Speaker71CineFullRear = SpeakerL | SpeakerR | SpeakerC | SpeakerLfe | SpeakerLs | SpeakerRs | SpeakerLcs | SpeakerRcs,
    /// <summary>
    /// L R C Lfe Ls Rs Sl Sr. Same as <see cref="Speaker71Music"/>.
    /// </summary>
    Speaker71CineSideFill = Speaker71Music,
    /// <summary>
    /// L R C Lfe Ls Rs Pl Pr.
    /// </summary>
    Speaker71Proximity = SpeakerL | SpeakerR | SpeakerC | SpeakerLfe | SpeakerLs | SpeakerRs | SpeakerPl | SpeakerPr,
    /// <summary>
    /// L R C Ls Rs Lc Rc S.
    /// </summary>
    Speaker80Cine = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerLc | SpeakerRc | SpeakerCs,
    /// <summary>
    /// L R C Lfe Ls Rs Lc Rc S.
    /// </summary>
    Speaker81Cine = Speaker80Cine | SpeakerLfe,
    /// <summary>
    /// L R C Ls Rs S Sl Sr.
    /// </summary>
    Speaker80Music = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerCs | SpeakerSl | SpeakerSr,
    /// <summary>
    /// L R C Lfe Ls Rs S Sl Sr.
    /// </summary>
    Speaker81Music = Speaker80Music | SpeakerLfe,
    /// <summary>
    /// L R C Ls Rs Lc Rc Sl Sr.
    /// </summary>
    Speaker90Cine = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerLc | SpeakerRc | SpeakerSl | SpeakerSr,
    /// <summary>
    /// L R C Lfe Ls Rs Lc Rc Sl Sr.
    /// </summary>
    Speaker91Cine = Speaker90Cine | SpeakerLfe,
    /// <summary>
    /// L R C Ls Rs Lc Rc S Sl Sr.
    /// </summary>
    Speaker100Cine = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerLc | SpeakerRc | SpeakerCs | SpeakerSl | SpeakerSr,
    /// <summary>
    /// L R C Lfe Ls Rs Lc Rc S Sl Sr.
    /// </summary>
    Speaker101Cine = Speaker100Cine | SpeakerLfe,
    /// <summary>
    /// Ambisonic 1st order, ACN ordering (4 channels).
    /// </summary>
    SpeakerAmbi1stOrderACN = SpeakerACN0 | SpeakerACN1 | SpeakerACN2 | SpeakerACN3,
    /// <summary>
    /// Ambisonic 2nd order, ACN ordering (9 channels).
    /// </summary>
    SpeakerAmbi2cdOrderACN = SpeakerAmbi1stOrderACN | SpeakerACN4 | SpeakerACN5 | SpeakerACN6 | SpeakerACN7 | SpeakerACN8,
    /// <summary>
    /// Ambisonic 3rd order, ACN ordering (16 channels).
    /// </summary>
    SpeakerAmbi3rdOrderACN = SpeakerAmbi2cdOrderACN | SpeakerACN9 | SpeakerACN10 | SpeakerACN11 | SpeakerACN12 | SpeakerACN13 | SpeakerACN14 | SpeakerACN15,
    /// <summary>
    /// Ambisonic 4th order, ACN ordering (25 channels).
    /// </summary>
    SpeakerAmbi4thOrderACN = SpeakerAmbi3rdOrderACN | SpeakerACN16 | SpeakerACN17 | SpeakerACN18 | SpeakerACN19 | SpeakerACN20 | SpeakerACN21 | SpeakerACN22 | SpeakerACN23 | SpeakerACN24,
    /// <summary>
    /// Ambisonic 5th order, ACN ordering (36 channels).
    /// </summary>
    SpeakerAmbi5thOrderACN = 0x000FFFFFFFFF,
    /// <summary>
    /// Ambisonic 6th order, ACN ordering (49 channels).
    /// </summary>
    SpeakerAmbi6thOrderACN = 0x0001FFFFFFFFFFFF,
    /// <summary>
    /// Ambisonic 7th order, ACN ordering (64 channels).
    /// </summary>
    SpeakerAmbi7thOrderACN = 0xFFFFFFFFFFFFFFFF,
    /// <summary>
    /// L R Ls Rs Tfl Tfr Trl Trr.
    /// </summary>
    Speaker80Cube = SpeakerL | SpeakerR | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr,
    /// <summary>
    /// L R Ls Rs Tfl Tfr Trl Trr. Same as <see cref="Speaker80Cube"/>.
    /// </summary>
    Speaker40_4 = Speaker80Cube,
    /// <summary>
    /// L R C Lfe Ls Rs S Tc.
    /// </summary>
    Speaker71CineTopCenter = SpeakerL | SpeakerR | SpeakerC | SpeakerLfe | SpeakerLs | SpeakerRs | SpeakerCs | SpeakerTc,
    /// <summary>
    /// L R C Lfe Ls Rs S Tfc.
    /// </summary>
    Speaker71CineCenterHigh = SpeakerL | SpeakerR | SpeakerC | SpeakerLfe | SpeakerLs | SpeakerRs | SpeakerCs | SpeakerTfc,
    /// <summary>
    /// L R C Ls Rs Tfl Tfr.
    /// </summary>
    Speaker70CineFrontHigh = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfr,
    /// <summary>
    /// L R C Ls Rs Tfl Tfr. Same as <see cref="Speaker70CineFrontHigh"/>.
    /// </summary>
    Speaker70MPEG3D = Speaker70CineFrontHigh,
    /// <summary>
    /// L R C Ls Rs Tfl Tfr. Same as <see cref="Speaker70CineFrontHigh"/>.
    /// </summary>
    Speaker50_2 = Speaker70CineFrontHigh,
    /// <summary>
    /// L R C Lfe Ls Rs Tfl Tfr.
    /// </summary>
    Speaker71CineFrontHigh = Speaker70CineFrontHigh | SpeakerLfe,
    /// <summary>
    /// L R C Lfe Ls Rs Tfl Tfr. Same as <see cref="Speaker71CineFrontHigh"/>.
    /// </summary>
    Speaker71MPEG3D = Speaker71CineFrontHigh,
    /// <summary>
    /// L R C Lfe Ls Rs Tfl Tfr. Same as <see cref="Speaker71CineFrontHigh"/>.
    /// </summary>
    Speaker51_2 = Speaker71CineFrontHigh,
    /// <summary>
    /// L R C Ls Rs Tsl Tsr.
    /// </summary>
    Speaker70CineSideHigh = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTsl | SpeakerTsr,
    /// <summary>
    /// L R C Ls Rs Tsl Tsr. Same as <see cref="Speaker70CineSideHigh"/>.
    /// </summary>
    Speaker50_2_TS = Speaker70CineSideHigh,
    /// <summary>
    /// L R C Lfe Ls Rs Tsl Tsr.
    /// </summary>
    Speaker71CineSideHigh = Speaker70CineSideHigh | SpeakerLfe,
    /// <summary>
    /// L R C Lfe Ls Rs Tsl Tsr. Same as <see cref="Speaker71CineSideHigh"/>.
    /// </summary>
    Speaker51_2_TS = Speaker71CineSideHigh,
    /// <summary>
    /// L R Lfe Ls Rs Tfl Tfc Tfr Bfc.
    /// </summary>
    Speaker81MPEG3D = SpeakerL | SpeakerR | SpeakerLfe | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerBfc,
    /// <summary>
    /// L R Lfe Ls Rs Tfl Tfc Tfr Bfc. Same as <see cref="Speaker81MPEG3D"/>.
    /// </summary>
    Speaker41_4_1 = Speaker81MPEG3D,
    /// <summary>
    /// L R C Ls Rs Tfl Tfr Trl Trr.
    /// </summary>
    Speaker90 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr,
    /// <summary>
    /// L R C Ls Rs Tfl Tfr Trl Trr. Same as <see cref="Speaker90"/>.
    /// </summary>
    Speaker50_4 = Speaker90,
    /// <summary>
    /// L R C Lfe Ls Rs Tfl Tfr Trl Trr.
    /// </summary>
    Speaker91 = Speaker90 | SpeakerLfe,
    /// <summary>
    /// L R C Lfe Ls Rs Tfl Tfr Trl Trr. Same as <see cref="Speaker91"/>.
    /// </summary>
    Speaker51_4 = Speaker91,
    /// <summary>
    /// L R C Ls Rs Tfl Tfr Trl Trr Bfc.
    /// </summary>
    Speaker50_4_1 = Speaker50_4 | SpeakerBfc,
    /// <summary>
    /// L R C Lfe Ls Rs Tfl Tfr Trl Trr Bfc.
    /// </summary>
    Speaker51_4_1 = Speaker50_4_1 | SpeakerLfe,
    /// <summary>
    /// L R C Ls Rs Sl Sr Tsl Tsr.
    /// </summary>
    Speaker70_2 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerSl | SpeakerSr | SpeakerTsl | SpeakerTsr,
    /// <summary>
    /// L R C Lfe Ls Rs Sl Sr Tsl Tsr.
    /// </summary>
    Speaker71_2 = Speaker70_2 | SpeakerLfe,
    /// <summary>
    /// L R C Lfe Ls Rs Sl Sr Tsl Tsr. Same as <see cref="Speaker71_2"/>.
    /// </summary>
    Speaker91Atmos = Speaker71_2,
    /// <summary>
    /// L R C Ls Rs Sl Sr Tfl Tfr.
    /// </summary>
    Speaker70_2_TF = Speaker70Music | SpeakerTfl | SpeakerTfr,
    /// <summary>
    /// L R C Lfe Ls Rs Sl Sr Tfl Tfr.
    /// </summary>
    Speaker71_2_TF = Speaker70_2_TF | SpeakerLfe,
    /// <summary>
    /// L R C Ls Rs Sl Sr Tfl Tfr Trc.
    /// </summary>
    Speaker70_3 = Speaker70_2_TF | SpeakerTrc,
    /// <summary>
    /// L R C Lfe Ls Rs Sl Sr Tfl Tfr Trc Lfe2.
    /// </summary>
    Speaker72_3 = Speaker70_3 | SpeakerLfe | SpeakerLfe2,
    /// <summary>
    /// L R C Ls Rs Sl Sr Tfl Tfr Trl Trr.
    /// </summary>
    Speaker70_4 = Speaker70_2_TF | SpeakerTrl | SpeakerTrr,
    /// <summary>
    /// L R C Lfe Ls Rs Sl Sr Tfl Tfr Trl Trr.
    /// </summary>
    Speaker71_4 = Speaker70_4 | SpeakerLfe,
    /// <summary>
    /// L R C Lfe Ls Rs Sl Sr Tfl Tfr Trl Trr. Same as <see cref="Speaker71_4"/>.
    /// </summary>
    Speaker111MPEG3D = Speaker71_4,
    /// <summary>
    /// L R C Ls Rs Sl Sr Tfl Tfr Trl Trr Tsl Tsr.
    /// </summary>
    Speaker70_6 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerSl | SpeakerSr | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerTsl | SpeakerTsr,
    /// <summary>
    /// L R C Lfe Ls Rs Sl Sr Tfl Tfr Trl Trr Tsl Tsr.
    /// </summary>
    Speaker71_6 = Speaker70_6 | SpeakerLfe,
    /// <summary>
    /// L R C Ls Rs Lc Rc Sl Sr Tfl Tfr Trl Trr.
    /// </summary>
    Speaker90_4 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerLc | SpeakerRc | SpeakerSl | SpeakerSr | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr,
    /// <summary>
    /// L R C Lfe Ls Rs Lc Rc Sl Sr Tfl Tfr Trl Trr.
    /// </summary>
    Speaker91_4 = Speaker90_4 | SpeakerLfe,
    /// <summary>
    /// L R C Ls Rs Lc Rc Sl Sr Tfl Tfr Trl Trr Tsl Tsr.
    /// </summary>
    Speaker90_6 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerLc | SpeakerRc | SpeakerSl | SpeakerSr | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerTsl | SpeakerTsr,
    /// <summary>
    /// L R C Lfe Ls Rs Lc Rc Sl Sr Tfl Tfr Trl Trr Tsl Tsr.
    /// </summary>
    Speaker91_6 = Speaker90_6 | SpeakerLfe,
    /// <summary>
    /// L R C Ls Rs Sl Sr Tfl Tfr Trl Trr Lw Rw.
    /// </summary>
    Speaker90_4_W = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerLw | SpeakerRw | SpeakerSl | SpeakerSr | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr,
    /// <summary>
    /// L R C Lfe Ls Rs Sl Sr Tfl Tfr Trl Trr Lw Rw.
    /// </summary>
    Speaker91_4_W = Speaker90_4_W | SpeakerLfe,
    /// <summary>
    /// L R C Ls Rs Sl Sr Tfl Tfr Trl Trr Tsl Tsr Lw Rw.
    /// </summary>
    Speaker90_6_W = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerLw | SpeakerRw | SpeakerSl | SpeakerSr | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerTsl | SpeakerTsr,
    /// <summary>
    /// L R C Lfe Ls Rs Sl Sr Tfl Tfr Trl Trr Tsl Tsr Lw Rw.
    /// </summary>
    Speaker91_6_W = Speaker90_6_W | SpeakerLfe,
    /// <summary>
    /// L R C Ls Rs Tc Tfl Tfr Trl Trr.
    /// </summary>
    Speaker100 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTc | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr,
    /// <summary>
    /// L R C Ls Rs Tc Tfl Tfr Trl Trr. Same as <see cref="Speaker100"/>.
    /// </summary>
    Speaker50_5 = Speaker100,
    /// <summary>
    /// L R C Lfe Ls Rs Tc Tfl Tfr Trl Trr.
    /// </summary>
    Speaker101 = Speaker50_5 | SpeakerLfe,
    /// <summary>
    /// L R C Lfe Ls Rs Tc Tfl Tfr Trl Trr. Same as <see cref="Speaker101"/>.
    /// </summary>
    Speaker101MPEG3D = Speaker101,
    /// <summary>
    /// L R C Lfe Ls Rs Tc Tfl Tfr Trl Trr. Same as <see cref="Speaker101"/>.
    /// </summary>
    Speaker51_5 = Speaker101,
    /// <summary>
    /// L R C Lfe Ls Rs Tfl Tfc Tfr Trl Trr Lfe2.
    /// </summary>
    Speaker102 = SpeakerL | SpeakerR | SpeakerC | SpeakerLfe | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerLfe2,
    /// <summary>
    /// L R C Lfe Ls Rs Tfl Tfc Tfr Trl Trr Lfe2. Same as <see cref="Speaker102"/>.
    /// </summary>
    Speaker52_5 = Speaker102,
    /// <summary>
    /// L R C Ls Rs Tc Tfl Tfc Tfr Trl Trr.
    /// </summary>
    Speaker110 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTc | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerTrl | SpeakerTrr,
    /// <summary>
    /// L R C Ls Rs Tc Tfl Tfc Tfr Trl Trr. Same as <see cref="Speaker110"/>.
    /// </summary>
    Speaker50_6 = Speaker110,
    /// <summary>
    /// L R C Lfe Ls Rs Tc Tfl Tfc Tfr Trl Trr.
    /// </summary>
    Speaker111 = Speaker110 | SpeakerLfe,
    /// <summary>
    /// L R C Lfe Ls Rs Tc Tfl Tfc Tfr Trl Trr. Same as <see cref="Speaker111"/>.
    /// </summary>
    Speaker51_6 = Speaker111,
    /// <summary>
    /// L R C Lfe Ls Rs Lc Rc Tfl Tfc Tfr Trl Trr Lfe2.
    /// </summary>
    Speaker122 = SpeakerL | SpeakerR | SpeakerC | SpeakerLfe | SpeakerLs | SpeakerRs | SpeakerLc | SpeakerRc | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerLfe2,
    /// <summary>
    /// L R C Lfe Ls Rs Lc Rc Tfl Tfc Tfr Trl Trr Lfe2. Same as <see cref="Speaker122"/>.
    /// </summary>
    Speaker72_5 = Speaker122,
    /// <summary>
    /// L R C Ls Rs Sl Sr Tc Tfl Tfc Tfr Trl Trr.
    /// </summary>
    Speaker130 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerSl | SpeakerSr | SpeakerTc | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerTrl | SpeakerTrr,
    /// <summary>
    /// L R C Lfe Ls Rs Sl Sr Tc Tfl Tfc Tfr Trl Trr.
    /// </summary>
    Speaker131 = Speaker130 | SpeakerLfe,
    /// <summary>
    /// L R Ls Rs Sl Sr Tfl Tfr Trl Trr Bfl Bfr Brl Brr.
    /// </summary>
    Speaker140 = SpeakerL | SpeakerR | SpeakerLs | SpeakerRs | SpeakerSl | SpeakerSr | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerBfl | SpeakerBfr | SpeakerBrl | SpeakerBrr,
    /// <summary>
    /// L R Ls Rs Sl Sr Tfl Tfr Trl Trr Bfl Bfr Brl Brr. Same as <see cref="Speaker140"/>.
    /// </summary>
    Speaker60_4_4 = Speaker140,
    /// <summary>
    /// L R C Ls Rs Lc Rc S Sl Sr Tc Tfl Tfc Tfr Trl Trc Trr Tsl Tsr Bfl Bfc Bfr.
    /// </summary>
    Speaker220 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerLc | SpeakerRc | SpeakerCs | SpeakerSl | SpeakerSr | SpeakerTc | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerTrl | SpeakerTrc | SpeakerTrr | SpeakerTsl | SpeakerTsr | SpeakerBfl | SpeakerBfc | SpeakerBfr,
    /// <summary>
    /// L R C Ls Rs Lc Rc S Sl Sr Tc Tfl Tfc Tfr Trl Trc Trr Tsl Tsr Bfl Bfc Bfr. Same as <see cref="Speaker220"/>.
    /// </summary>
    Speaker100_9_3 = Speaker220,
    /// <summary>
    /// L R C Lfe Ls Rs Lc Rc S Sl Sr Tc Tfl Tfc Tfr Trl Trc Trr Lfe2 Tsl Tsr Bfl Bfc Bfr.
    /// </summary>
    Speaker222 = SpeakerL | SpeakerR | SpeakerC | SpeakerLfe | SpeakerLs | SpeakerRs | SpeakerLc | SpeakerRc | SpeakerCs | SpeakerSl | SpeakerSr | SpeakerTc | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerTrl | SpeakerTrc | SpeakerTrr | SpeakerLfe2 | SpeakerTsl | SpeakerTsr | SpeakerBfl | SpeakerBfc | SpeakerBfr,
    /// <summary>
    /// L R C Lfe Ls Rs Lc Rc S Sl Sr Tc Tfl Tfc Tfr Trl Trc Trr Lfe2 Tsl Tsr Bfl Bfc Bfr. Same as <see cref="Speaker222"/>.
    /// </summary>
    Speaker102_9_3 = Speaker222,
    /// <summary>
    /// L R C Ls Rs Tfl Tfc Tfr Trl Trr Bfl Bfc Bfr.
    /// </summary>
    Speaker50_5_3 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerBfl | SpeakerBfc | SpeakerBfr,
    /// <summary>
    /// L R C Lfe Ls Rs Tfl Tfc Tfr Trl Trr Bfl Bfc Bfr.
    /// </summary>
    Speaker51_5_3 = Speaker50_5_3 | SpeakerLfe,
    /// <summary>
    /// L R C Ls Rs Tsl Tsr Bfl Bfr.
    /// </summary>
    Speaker50_2_2 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTsl | SpeakerTsr | SpeakerBfl | SpeakerBfr,
    /// <summary>
    /// L R C Ls Rs Tfl Tfr Trl Trr Bfl Bfr.
    /// </summary>
    Speaker50_4_2 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerBfl | SpeakerBfr,
    /// <summary>
    /// L R C Ls Rs Sl Sr Tfl Tfr Trl Trr Bfl Bfr.
    /// </summary>
    Speaker70_4_2 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerSl | SpeakerSr | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerBfl | SpeakerBfr,
    /// <summary>
    /// L R C Ls Rs Tfl Tfc Tfr Trl Trr.
    /// </summary>
    Speaker50_5_Sony = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerTrl | SpeakerTrr,
    /// <summary>
    /// C S Sl Sr Tsl Tsr Bsl Bsr.
    /// </summary>
    Speaker40_2_2 = SpeakerC | SpeakerSl | SpeakerSr | SpeakerCs | SpeakerTsl | SpeakerTsr | SpeakerBsl | SpeakerBsr,
    /// <summary>
    /// L R Ls Rs Tfl Tfr Trl Trr Bfl Bfr.
    /// </summary>
    Speaker40_4_2 = SpeakerL | SpeakerR | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerBfl | SpeakerBfr,
    /// <summary>
    /// L R C Ls Rs Tfl Tfc Tfr Bfl Bfr.
    /// </summary>
    Speaker50_3_2 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerBfl | SpeakerBfr,
    /// <summary>
    /// L R C Tfl Tfc Tfr Trl Trr Bfl Bfr.
    /// </summary>
    Speaker30_5_2 = SpeakerL | SpeakerR | SpeakerC | SpeakerTfl | SpeakerTfc | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerBfl | SpeakerBfr,
    /// <summary>
    /// L R Ls Rs Tfl Tfr Trl Trr Bfl Bfr Brl Brr.
    /// </summary>
    Speaker40_4_4 = SpeakerL | SpeakerR | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerBfl | SpeakerBfr | SpeakerBrl | SpeakerBrr,
    /// <summary>
    /// L R C Ls Rs Tfl Tfr Trl Trr Bfl Bfr Brl Brr.
    /// </summary>
    Speaker50_4_4 = SpeakerL | SpeakerR | SpeakerC | SpeakerLs | SpeakerRs | SpeakerTfl | SpeakerTfr | SpeakerTrl | SpeakerTrr | SpeakerBfl | SpeakerBfr | SpeakerBrl | SpeakerBrr,
}

/// <summary>
/// Specifies the flags of a context menu item.
/// </summary>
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

/// <summary>
/// Provides extension methods for <see cref="SpeakerArrangement"/>.
/// </summary>
public static class SpeakerArrangementExtensions
{
    /// <summary>
    /// Gets the number of channels in the speaker arrangement.
    /// </summary>
    /// <param name="speakerArrangement">The speaker arrangement.</param>
    /// <returns>The number of speaker bits that are set.</returns>
    public static int GetChannelCount(this SpeakerArrangement speakerArrangement)
    {
        return BitOperations.PopCount((ulong)speakerArrangement);
    }
}
