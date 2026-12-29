''' <summary>
''' Defines the font-independent glyphs available through the WindowsFontIcons library.
''' </summary>
''' <remarks>
''' The numeric values of this enumeration represent indices into a glyph provider's
''' code point array rather than Unicode code points.
''' The availability and appearance of each glyph depend on the selected font provider.
''' </remarks>
Public Enum Glyph As Integer

	''' <summary>Represents accepting or confirming an action.</summary>
	[Accept] = 0

	''' <summary>Represents adding an item.</summary>
	[Add] = 1

	''' <summary>Represents deleting an item.</summary>
	[Delete] = 2

	''' <summary>Represents saving changes.</summary>
	[Save] = 3

	''' <summary>Represents a user account.</summary>
	[Account] = 4

	''' <summary>Represents adding a friend or contact.</summary>
	[AddFriend] = 5

	''' <summary>Represents administrative access or privileges.</summary>
	[Admin] = 6

	''' <summary>Represents center alignment.</summary>
	[AlignCenter] = 7

	''' <summary>Represents left alignment.</summary>
	[AlignLeft] = 8

	''' <summary>Represents right alignment.</summary>
	[AlignRight] = 9

	''' <summary>Represents viewing all applications.</summary>
	[AllApps] = 10

	''' <summary>Represents attaching a file or item.</summary>
	[Attach] = 11

	''' <summary>Represents attaching an image from a camera.</summary>
	[AttachCamera] = 12

	''' <summary>Represents audio content.</summary>
	[Audio] = 13

	''' <summary>Represents navigating backward.</summary>
	[Back] = 14

	''' <summary>Represents returning to windowed mode.</summary>
	[BackToWindow] = 15

	''' <summary>Represents blocking a contact.</summary>
	[BlockContact] = 16

	''' <summary>Represents bold text formatting.</summary>
	[Bold] = 17

	''' <summary>Represents bookmarks.</summary>
	[Bookmarks] = 18

	''' <summary>Represents browsing photographs.</summary>
	[BrowsePhotos] = 19

	''' <summary>Represents a bulleted list.</summary>
	[Bullets] = 20

	''' <summary>Represents a calculator.</summary>
	[Calculator] = 21

	''' <summary>Represents a calendar.</summary>
	[Calendar] = 22

	''' <summary>Represents a daily calendar view.</summary>
	[CalendarDay] = 23

	''' <summary>Represents responding to a calendar invitation.</summary>
	[CalendarReply] = 24

	''' <summary>Represents a weekly calendar view.</summary>
	[CalendarWeek] = 25

	''' <summary>Represents a camera.</summary>
	[Camera] = 26

	''' <summary>Represents canceling an operation.</summary>
	[Cancel] = 27

	''' <summary>Represents a caption.</summary>
	[Caption] = 28

	''' <summary>Represents a mobile phone.</summary>
	[CellPhone] = 29

	''' <summary>Represents a text character or symbol.</summary>
	[Character] = 30

	''' <summary>Represents clearing content or a value.</summary>
	[Clear] = 31

	''' <summary>Represents clearing the current selection.</summary>
	[ClearSelection] = 32

	''' <summary>Represents a clock or time.</summary>
	[Clock] = 33

	''' <summary>Represents closed captioning.</summary>
	[ClosedCaption] = 34

	''' <summary>Represents closing a pane.</summary>
	[ClosePane] = 35

	''' <summary>Represents a comment.</summary>
	[Comment] = 36

	''' <summary>Represents a contact.</summary>
	[Contact] = 37

	''' <summary>Represents an alternative contact icon.</summary>
	[Contact2] = 38

	''' <summary>Represents contact information.</summary>
	[ContactInfo] = 39

	''' <summary>Represents a contact's presence or availability.</summary>
	[ContactPresence] = 40

	''' <summary>Represents copying content.</summary>
	[Copy] = 41

	''' <summary>Represents cropping an image.</summary>
	[Crop] = 42

	''' <summary>Represents cutting content.</summary>
	[Cut] = 43

	''' <summary>Represents navigation directions.</summary>
	[Directions] = 44

	''' <summary>Represents disabling updates.</summary>
	[DisableUpdates] = 45

	''' <summary>Represents disconnecting a mapped drive.</summary>
	[DisconnectDrive] = 46

	''' <summary>Represents expressing disapproval.</summary>
	[Dislike] = 47

	''' <summary>Represents docking an item to the bottom.</summary>
	[DockBottom] = 48

	''' <summary>Represents docking an item to the left.</summary>
	[DockLeft] = 49

	''' <summary>Represents docking an item to the right.</summary>
	[DockRight] = 50

	''' <summary>Represents a document.</summary>
	[Document] = 51

	''' <summary>Represents downloading content.</summary>
	[Download] = 52

	''' <summary>Represents editing content.</summary>
	[Edit] = 53

	''' <summary>Represents an emoji.</summary>
	[Emoji] = 54

	''' <summary>Represents an alternative emoji icon.</summary>
	[Emoji2] = 55

	''' <summary>Represents a favorite item.</summary>
	[Favorite] = 56

	''' <summary>Represents filtering items or results.</summary>
	[Filter] = 57

	''' <summary>Represents finding or searching for content.</summary>
	[Find] = 58

	''' <summary>Represents flagging an item.</summary>
	[Flag] = 59

	''' <summary>Represents a folder.</summary>
	[Folder] = 60

	''' <summary>Represents a font or typeface.</summary>
	[Font] = 61

	''' <summary>Represents changing the font color.</summary>
	[FontColor] = 62

	''' <summary>Represents decreasing the font size.</summary>
	[FontDecrease] = 63

	''' <summary>Represents increasing the font size.</summary>
	[FontIncrease] = 64

	''' <summary>Represents selecting or changing the font size.</summary>
	[FontSize] = 65

	''' <summary>Represents navigating forward.</summary>
	[Forward] = 66

	''' <summary>Represents a four-bar signal strength indicator.</summary>
	[FourBars] = 67

	''' <summary>Represents entering full-screen mode.</summary>
	[FullScreen] = 68

	''' <summary>Represents a global navigation menu.</summary>
	[GlobalNavigationButton] = 69

	''' <summary>Represents a globe or internet-related functionality.</summary>
	[Globe] = 70

	''' <summary>Represents proceeding to a destination or executing an action.</summary>
	[Go] = 71

	''' <summary>Represents navigating to the beginning.</summary>
	[GoToStart] = 72

	''' <summary>Represents navigating to the current date.</summary>
	[GoToToday] = 73

	''' <summary>Represents ending a telephone or communication call.</summary>
	[HangUp] = 74

	''' <summary>Represents help or assistance.</summary>
	[Help] = 75

	''' <summary>Represents hiding blind carbon copy recipients.</summary>
	[HideBcc] = 76

	''' <summary>Represents highlighting content.</summary>
	[Highlight] = 77

	''' <summary>Represents navigating to a home page or view.</summary>
	[Home] = 78

	''' <summary>Represents importing an item.</summary>
	[Import] = 79

	''' <summary>Represents importing all available items.</summary>
	[ImportAll] = 80

	''' <summary>Represents marking an item as important.</summary>
	[Important] = 81

	''' <summary>Represents italic text formatting.</summary>
	[Italic] = 82

	''' <summary>Represents a keyboard.</summary>
	[Keyboard] = 83

	''' <summary>Represents leaving a chat or conversation.</summary>
	[LeaveChat] = 84

	''' <summary>Represents a library or collection of items.</summary>
	[Library] = 85

	''' <summary>Represents expressing approval.</summary>
	[Like] = 86

	''' <summary>Represents approval and disapproval options.</summary>
	[LikeDislike] = 87

	''' <summary>Represents a hyperlink or connection.</summary>
	[Link] = 88

	''' <summary>Represents a list of items.</summary>
	[List] = 89

	''' <summary>Represents electronic mail.</summary>
	[Mail] = 90

	''' <summary>Represents a filled electronic mail icon.</summary>
	[MailFilled] = 91

	''' <summary>Represents forwarding an email message.</summary>
	[MailForward] = 92

	''' <summary>Represents replying to an email message.</summary>
	[MailReply] = 93

	''' <summary>Represents replying to all recipients of an email message.</summary>
	[MailReplyAll] = 94

	''' <summary>Represents managing items or settings.</summary>
	[Manage] = 95

	''' <summary>Represents a geographical map.</summary>
	[Map] = 96

	''' <summary>Represents mapping a network drive.</summary>
	[MapDrive] = 97

	''' <summary>Represents a location marker on a map.</summary>
	[MapPin] = 98

	''' <summary>Represents a memo or note.</summary>
	[Memo] = 99

	''' <summary>Represents a message.</summary>
	[Message] = 100

	''' <summary>Represents a microphone.</summary>
	[Microphone] = 101

	''' <summary>Represents additional options or actions.</summary>
	[More] = 102

	''' <summary>Represents moving an item to a folder.</summary>
	[MoveToFolder] = 103

	''' <summary>Represents information about music or audio content.</summary>
	[MusicInfo] = 104

	''' <summary>Represents muting audio.</summary>
	[Mute] = 105

	''' <summary>Represents creating a new folder.</summary>
	[NewFolder] = 106

	''' <summary>Represents opening a new window.</summary>
	[NewWindow] = 107

	''' <summary>Represents navigating to the next item.</summary>
	[Next] = 108

	''' <summary>Represents a one-bar signal strength indicator.</summary>
	[OneBar] = 109

	''' <summary>Represents opening a file.</summary>
	[OpenFile] = 110

	''' <summary>Represents opening locally stored content.</summary>
	[OpenLocal] = 111

	''' <summary>Represents opening a pane.</summary>
	[OpenPane] = 112

	''' <summary>Represents opening an item with a selected application.</summary>
	[OpenWith] = 113

	''' <summary>Represents changing the display or document orientation.</summary>
	[Orientation] = 114

	''' <summary>Represents another user or account.</summary>
	[OtherUser] = 115

	''' <summary>Represents an outlined star.</summary>
	[OutlineStar] = 116

	''' <summary>Represents a page.</summary>
	[Page] = 117

	''' <summary>Represents an alternative page icon.</summary>
	[Page2] = 118

	''' <summary>Represents pasting content.</summary>
	[Paste] = 119

	''' <summary>Represents pausing playback or an operation.</summary>
	[Pause] = 120

	''' <summary>Represents a group of people or contacts.</summary>
	[People] = 121

	''' <summary>Represents access permissions.</summary>
	[Permissions] = 122

	''' <summary>Represents a telephone or telephone call.</summary>
	[Phone] = 123

	''' <summary>Represents a telephone directory or address book.</summary>
	[PhoneBook] = 124

	''' <summary>Represents pictures or image files.</summary>
	[Pictures] = 125

	''' <summary>Represents pinning an item.</summary>
	[Pin] = 126

	''' <summary>Represents a placeholder icon.</summary>
	[Placeholder] = 127

	''' <summary>Represents starting or resuming playback.</summary>
	[Play] = 128

	''' <summary>Represents posting an update.</summary>
	[PostUpdate] = 129

	''' <summary>Represents previewing content.</summary>
	[Preview] = 130

	''' <summary>Represents previewing linked content.</summary>
	[PreviewLink] = 131

	''' <summary>Represents navigating to the previous item.</summary>
	[Previous] = 132

	''' <summary>Represents printing content.</summary>
	[Print] = 133

	''' <summary>Represents the priority of an item.</summary>
	[Priority] = 134

	''' <summary>Represents a protected or secured document.</summary>
	[ProtectedDocument] = 135

	''' <summary>Represents reading content or marking an item as read.</summary>
	[Read] = 136

	''' <summary>Represents reapplying a previously undone action.</summary>
	[Redo] = 137

	''' <summary>Represents refreshing content or data.</summary>
	[Refresh] = 138

	''' <summary>Represents remote access or connectivity.</summary>
	[Remote] = 139

	''' <summary>Represents removing an item.</summary>
	[Remove] = 140

	''' <summary>Represents renaming an item.</summary>
	[Rename] = 141

	''' <summary>Represents repairing or troubleshooting an item.</summary>
	[Repair] = 142

	''' <summary>Represents repeating all items during playback.</summary>
	[RepeatAll] = 143

	''' <summary>Represents repeating a single item during playback.</summary>
	[RepeatOne] = 144

	''' <summary>Represents reporting a compromised account.</summary>
	[ReportHacked] = 145

	''' <summary>Represents sharing previously shared content.</summary>
	[ReShare] = 146

	''' <summary>Represents rotating an item.</summary>
	[Rotate] = 147

	''' <summary>Represents switching or rotating a camera.</summary>
	[RotateCamera] = 148

	''' <summary>Represents saving content to local storage.</summary>
	[SaveLocal] = 149

	''' <summary>Represents scanning an item.</summary>
	[Scan] = 150

	''' <summary>Represents selecting all available items.</summary>
	[SelectAll] = 151

	''' <summary>Represents sending a message or item.</summary>
	[Send] = 152

	''' <summary>Represents setting the lock screen.</summary>
	[SetLockScreen] = 153

	''' <summary>Represents setting or configuring a tile.</summary>
	[SetTile] = 154

	''' <summary>Represents application or system settings.</summary>
	[Setting] = 155

	''' <summary>Represents sharing content.</summary>
	[Share] = 156

	''' <summary>Represents shopping or accessing a store.</summary>
	[Shop] = 157

	''' <summary>Represents showing blind carbon copy recipients.</summary>
	[ShowBcc] = 158

	''' <summary>Represents displaying results.</summary>
	[ShowResults] = 159

	''' <summary>Represents playing items in a randomized order.</summary>
	[Shuffle] = 160

	''' <summary>Represents starting or displaying a slideshow.</summary>
	[SlideShow] = 161

	''' <summary>Represents a filled star.</summary>
	[SolidStar] = 162

	''' <summary>Represents sorting items.</summary>
	[Sort] = 163

	''' <summary>Represents stopping playback or an operation.</summary>
	[Stop] = 164

	''' <summary>Represents stopping a slideshow.</summary>
	[StopSlideShow] = 165

	''' <summary>Represents a street-level map view.</summary>
	[Street] = 166

	''' <summary>Represents switching between items or states.</summary>
	[Switch] = 167

	''' <summary>Represents switching between applications.</summary>
	[SwitchApps] = 168

	''' <summary>Represents synchronizing content or data.</summary>
	[Sync] = 169

	''' <summary>Represents synchronizing a folder.</summary>
	[SyncFolder] = 170

	''' <summary>Represents a tag or label.</summary>
	[Tag] = 171

	''' <summary>Represents a target or destination.</summary>
	[Target] = 172

	''' <summary>Represents a three-bar signal strength indicator.</summary>
	[ThreeBars] = 173

	''' <summary>Represents a touch input pointer.</summary>
	[TouchPointer] = 174

	''' <summary>Represents trimming media content.</summary>
	[Trim] = 175

	''' <summary>Represents a two-bar signal strength indicator.</summary>
	[TwoBars] = 176

	''' <summary>Represents a two-page document view.</summary>
	[TwoPage] = 177

	''' <summary>Represents underlined text formatting.</summary>
	[Underline] = 178

	''' <summary>Represents reversing a previously performed action.</summary>
	[Undo] = 179

	''' <summary>Represents removing an item from favorites.</summary>
	[UnFavorite] = 180

	''' <summary>Represents unpinning an item.</summary>
	[UnPin] = 181

	''' <summary>Represents disabling synchronization for a folder.</summary>
	[UnSyncFolder] = 182

	''' <summary>Represents navigating upward or to a parent location.</summary>
	[Up] = 183

	''' <summary>Represents uploading content.</summary>
	[Upload] = 184

	''' <summary>Represents video content.</summary>
	[Video] = 185

	''' <summary>Represents a video call or conversation.</summary>
	[VideoChat] = 186

	''' <summary>Represents viewing an item or content.</summary>
	[View] = 187

	''' <summary>Represents viewing all available items.</summary>
	[ViewAll] = 188

	''' <summary>Represents audio volume.</summary>
	[Volume] = 189

	''' <summary>Represents a webcam.</summary>
	[WebCam] = 190

	''' <summary>Represents the world or global functionality.</summary>
	[World] = 191

	''' <summary>Represents an Xbox One console.</summary>
	[XboxOneConsole] = 192

	''' <summary>Represents a zero-bar signal strength indicator.</summary>
	[ZeroBars] = 193

	''' <summary>Represents zooming or magnification.</summary>
	[Zoom] = 194

	''' <summary>Represents increasing the zoom level.</summary>
	[ZoomIn] = 195

	''' <summary>Represents decreasing the zoom level.</summary>
	[ZoomOut] = 196

End Enum
