Namespace Providers

	''' <summary>
	''' Provides glyph mappings for the Segoe Fluent Icons font introduced with Windows 11.
	''' </summary>
	''' <remarks>
	''' The Segoe Fluent Icons font must be installed on the system before
	''' this provider can be used to render glyphs.
	''' Not all members of the <see cref="Glyph"/> enumeration are necessarily supported.
	''' </remarks>
	Public NotInheritable Class SegoeFluentIconsGlyphProvider
		Inherits GlyphProviderBase

		Private Shared ReadOnly CodePoints As Integer() = {
			&HE8FB, ' Accept
			&HE710, ' Add
			&HE74D, ' Delete
			&HE74E, ' Save
			&HE910, ' Account
			&HE8FA, ' AddFriend
			&HE7EF, ' Admin
			&HE8E3, ' AlignCenter
			&HE8E4, ' AlignLeft
			&HE8E2, ' AlignRight
			&HE71D, ' AllApps
			&HE723, ' Attach
			&HE8A2, ' AttachCamera
			&HE8D6, ' Audio
			&HE72B, ' Back
			&HE73F, ' BackToWindow
			&HE8F8, ' BlockContact
			&HE8DD, ' Bold
			&HE8A4, ' Bookmarks
			&HE7C5, ' BrowsePhotos
			&HE8FD, ' Bullets
			&HE8EF, ' Calculator
			&HE787, ' Calendar
			&HE8BF, ' CalendarDay
			&HE8F5, ' CalendarReply
			&HE8C0, ' CalendarWeek
			&HE722, ' Camera
			&HE711, ' Cancel
			&HE8BA, ' Caption
			&HE8EA, ' CellPhone
			&HE8C1, ' Character
			&HE894, ' Clear
			&HE8E6, ' ClearSelection
			&HE823, ' Clock
			&HE7F0, ' ClosedCaption
			&HE89F, ' ClosePane
			&HE90A, ' Comment
			&HE77B, ' Contact
			&HE8D4, ' Contact2
			&HE779, ' ContactInfo
			&HE8CF, ' ContactPresence
			&HE8C8, ' Copy
			&HE7A8, ' Crop
			&HE8C6, ' Cut
			&HE8F0, ' Directions
			&HE8D8, ' DisableUpdates
			&HE8CD, ' DisconnectDrive
			&HE8E0, ' Dislike
			&HE90E, ' DockBottom
			&HE90C, ' DockLeft
			&HE90D, ' DockRight
			&HE8A5, ' Document
			&HE896, ' Download
			&HE70F, ' Edit
			&HE899, ' Emoji
			&HE76E, ' Emoji2
			&HE734, ' Favorite
			&HE71C, ' Filter
			&HE721, ' Find
			&HE7C1, ' Flag
			&HE8B7, ' Folder
			&HE8D2, ' Font
			&HE8D3, ' FontColor
			&HE8E7, ' FontDecrease
			&HE8E8, ' FontIncrease
			&HE8E9, ' FontSize
			&HE72A, ' Forward
			&HE908, ' FourBars
			&HE740, ' FullScreen
			&HE700, ' GlobalNavigationButton
			&HE774, ' Globe
			&HE8AD, ' Go
			&HE8FC, ' GoToStart
			&HE8D1, ' GoToToday
			&HE778, ' HangUp
			&HE897, ' Help
			&HE8C5, ' HideBcc
			&HE7E6, ' Highlight
			&HE80F, ' Home
			&HE8B5, ' Import
			&HE8B6, ' ImportAll
			&HE8C9, ' Important
			&HE8DB, ' Italic
			&HE765, ' Keyboard
			&HE89B, ' LeaveChat
			&HE8F1, ' Library
			&HE8E1, ' Like
			&HE8DF, ' LikeDislike
			&HE71B, ' Link
			&HEA37, ' List
			&HE715, ' Mail
			&HE8A8, ' MailFilled
			&HE89C, ' MailForward
			&HE8CA, ' MailReply
			&HE8C2, ' MailReplyAll
			&HE912, ' Manage
			&HE707, ' Map
			&HE8CE, ' MapDrive
			&HE7B7, ' MapPin
			&HE77C, ' Memo
			&HE8BD, ' Message
			&HE720, ' Microphone
			&HE712, ' More
			&HE8DE, ' MoveToFolder
			&HE90B, ' MusicInfo
			&HE74F, ' Mute
			&HE8F4, ' NewFolder
			&HE78B, ' NewWindow
			&HE893, ' Next
			&HE905, ' OneBar
			&HE8E5, ' OpenFile
			&HE8DA, ' OpenLocal
			&HE8A0, ' OpenPane
			&HE7AC, ' OpenWith
			&HE8B4, ' Orientation
			&HE7EE, ' OtherUser
			&HE734, ' OutlineStar
			&HE729, ' Page
			&HE7C3, ' Page2
			&HE77F, ' Paste
			&HE769, ' Pause
			&HE716, ' People
			&HE8D7, ' Permissions
			&HE717, ' Phone
			&HE780, ' PhoneBook
			&HE8B9, ' Pictures
			&HE718, ' Pin
			&HE18A, ' Placeholder
			&HE768, ' Play
			&HE8F3, ' PostUpdate
			&HE8FF, ' Preview
			&HE8A1, ' PreviewLink
			&HE892, ' Previous
			&HE749, ' Print
			&HE8D0, ' Priority
			&HE8A6, ' ProtectedDocument
			&HE8C3, ' Read
			&HE7A6, ' Redo
			&HE72C, ' Refresh
			&HE8AF, ' Remote
			&HE738, ' Remove
			&HE8AC, ' Rename
			&HE90F, ' Repair
			&HE8EE, ' RepeatAll
			&HE8ED, ' RepeatOne
			&HE730, ' ReportHacked
			&HE8EB, ' ReShare
			&HE7AD, ' Rotate
			&HE89E, ' RotateCamera
			&HE78C, ' SaveLocal
			&HE8FE, ' Scan
			&HE8B3, ' SelectAll
			&HE724, ' Send
			&HE7B5, ' SetLockScreen
			&HE97B, ' SetTile
			&HE713, ' Setting
			&HE72D, ' Share
			&HE719, ' Shop
			&HE8C4, ' ShowBcc
			&HE8BC, ' ShowResults
			&HE8B1, ' Shuffle
			&HE786, ' SlideShow
			&HE735, ' SolidStar
			&HE8CB, ' Sort
			&HE71A, ' Stop
			&HE620, ' StopSlideShow
			&HE913, ' Street
			&HE8AB, ' Switch
			&HE8F9, ' SwitchApps
			&HE895, ' Sync
			&HE8F7, ' SyncFolder
			&HE8EC, ' Tag
			&HE81D, ' Target
			&HE907, ' ThreeBars
			&HE7C9, ' TouchPointer
			&HE78A, ' Trim
			&HE906, ' TwoBars
			&HE89A, ' TwoPage
			&HE8DC, ' Underline
			&HE7A7, ' Undo
			&HE8D9, ' UnFavorite
			&HE77A, ' UnPin
			&HE8F6, ' UnSyncFolder
			&HE74A, ' Up
			&HE898, ' Upload
			&HE714, ' Video
			&HE8AA, ' VideoChat
			&HE890, ' View
			&HE8A9, ' ViewAll
			&HE767, ' Volume
			&HE8B8, ' WebCam
			&HE909, ' World
			&HE990, ' XboxOneConsole
			&HE904, ' ZeroBars
			&HE71E, ' Zoom
			&HE8A3, ' ZoomIn
			&HE71F ' ZoomOut
		}

		''' <summary>
		''' Specifies the name of the font family associated with this provider.
		''' </summary>
		Friend Const FontName As String = "Segoe Fluent Icons"

		''' <summary>
		''' Initializes a new instance of the <see cref="SegoeFluentIconsGlyphProvider"/> class.
		''' </summary>
		Public Sub New()
			MyBase.New(FontName, CodePoints)
		End Sub

	End Class

End Namespace
