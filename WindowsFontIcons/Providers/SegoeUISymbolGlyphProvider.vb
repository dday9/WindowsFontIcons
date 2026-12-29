Namespace Providers

	''' <summary>
	''' Provides glyph mappings for the Segoe UI Symbol font.
	''' </summary>
	''' <remarks>
	''' This provider supplies mappings for legacy Windows icon glyphs,
	''' including those available in Windows 8 and Windows 8.1.
	''' The Segoe UI Symbol font must be installed on the system before
	''' this provider can be used to render glyphs.
	''' Not all members of the <see cref="Glyph"/> enumeration are supported.
	''' </remarks>
	Public NotInheritable Class SegoeUISymbolGlyphProvider
		Inherits GlyphProviderBase

		Private Shared ReadOnly CodePoints As Integer() = {
			&HE10B, ' Accept
			&HE109, ' Add
			&HE107, ' Delete
			&HE105, ' Save
			&HE168, ' Account
			&HE1E2, ' AddFriend
			&HE1A7, ' Admin
			&HE1A1, ' AlignCenter
			&HE1A2, ' AlignLeft
			&HE1A0, ' AlignRight
			&HE179, ' AllApps
			&HE16C, ' Attach
			&HE12D, ' AttachCamera
			&HE189, ' Audio
			&HE112, ' Back
			&HE1D8, ' BackToWindow
			&HE1E0, ' BlockContact
			&HE19B, ' Bold
			&HE12F, ' Bookmarks
			&HE155, ' BrowsePhotos
			&HE133, ' Bullets
			&HE1D0, ' Calculator
			&HE163, ' Calendar
			&HE161, ' CalendarDay
			&HE1DB, ' CalendarReply
			&HE162, ' CalendarWeek
			&HE114, ' Camera
			&HE10A, ' Cancel
			&HE15A, ' Caption
			&HE1C9, ' CellPhone
			&HE164, ' Character
			&HE106, ' Clear
			&HE1C5, ' ClearSelection
			&HE121, ' Clock
			&HE190, ' ClosedCaption
			&HE127, ' ClosePane
			&HE134, ' Comment
			&HE13D, ' Contact
			&HE187, ' Contact2
			&HE136, ' ContactInfo
			&HE181, ' ContactPresence
			&HE16F, ' Copy
			&HE123, ' Crop
			&HE16B, ' Cut
			&HE1D1, ' Directions
			&HE194, ' DisableUpdates
			&HE17A, ' DisconnectDrive
			&HE19E, ' Dislike
			&HE147, ' DockBottom
			&HE145, ' DockLeft
			&HE146, ' DockRight
			&HE130, ' Document
			&HE118, ' Download
			&HE104, ' Edit
			&HE11D, ' Emoji
			&HE170, ' Emoji2
			&HE113, ' Favorite
			&HE16E, ' Filter
			&HE11A, ' Find
			&HE129, ' Flag
			&HE188, ' Folder
			&HE185, ' Font
			&HE186, ' FontColor
			&HE1C6, ' FontDecrease
			&HE1C7, ' FontIncrease
			&HE1C8, ' FontSize
			&HE111, ' Forward
			&HE1E9, ' FourBars
			&HE1D9, ' FullScreen
			-1, ' GlobalNavigationButton
			&HE12B, ' Globe
			&HE143, ' Go
			&HE1E4, ' GoToStart
			&HE184, ' GoToToday
			&HE137, ' HangUp
			&HE11B, ' Help
			&HE16A, ' HideBcc
			&HE193, ' Highlight
			&HE10F, ' Home
			&HE150, ' Import
			&HE151, ' ImportAll
			&HE171, ' Important
			&HE199, ' Italic
			&HE144, ' Keyboard
			&HE11F, ' LeaveChat
			&HE1D3, ' Library
			&HE19F, ' Like
			&HE19D, ' LikeDislike
			&HE167, ' Link
			&HE14C, ' List
			&HE119, ' Mail
			&HE135, ' MailFilled
			&HE120, ' MailForward
			&HE172, ' MailReply
			&HE165, ' MailReplyAll
			&HE178, ' Manage
			&HE1C4, ' Map
			&HE17B, ' MapDrive
			&HE139, ' MapPin
			&HE1D5, ' Memo
			&HE15F, ' Message
			&HE1D6, ' Microphone
			&HE10C, ' More
			&HE19C, ' MoveToFolder
			&HE142, ' MusicInfo
			&HE198, ' Mute
			&HE1DA, ' NewFolder
			&HE17C, ' NewWindow
			&HE101, ' Next
			&HE1E6, ' OneBar
			&HE1A5, ' OpenFile
			&HE197, ' OpenLocal
			&HE126, ' OpenPane
			&HE17D, ' OpenWith
			&HE14F, ' Orientation
			&HE1A6, ' OtherUser
			&HE1CE, ' OutlineStar
			&HE132, ' Page
			&HE160, ' Page2
			&HE16D, ' Paste
			&HE103, ' Pause
			&HE125, ' People
			&HE192, ' Permissions
			&HE13A, ' Phone
			&HE1D4, ' PhoneBook
			&HE158, ' Pictures
			&HE141, ' Pin
			&HE18A, ' Placeholder
			&HE102, ' Play
			&HE1D7, ' PostUpdate
			&HE295, ' Preview
			&HE12A, ' PreviewLink
			&HE100, ' Previous
			-1, ' Print
			&HE182, ' Priority
			&HE131, ' ProtectedDocument
			&HE166, ' Read
			&HE10D, ' Redo
			&HE149, ' Refresh
			&HE148, ' Remote
			&HE108, ' Remove
			&HE13E, ' Rename
			&HE15E, ' Repair
			&HE1CD, ' RepeatAll
			&HE1CC, ' RepeatOne
			&HE1DE, ' ReportHacked
			&HE1CA, ' ReShare
			&HE14A, ' Rotate
			&HE124, ' RotateCamera
			&HE159, ' SaveLocal
			&HE294, ' Scan
			&HE14E, ' SelectAll
			&HE122, ' Send
			&HE18C, ' SetLockScreen
			&HE18D, ' SetTile
			&HE115, ' Setting
			-1, ' Share
			&HE14D, ' Shop
			&HE169, ' ShowBcc
			&HE15C, ' ShowResults
			&HE14B, ' Shuffle
			&HE173, ' SlideShow
			&HE1CF, ' SolidStar
			&HE174, ' Sort
			&HE15B, ' Stop
			&HE191, ' StopSlideShow
			&HE1C3, ' Street
			&HE13C, ' Switch
			&HE1E1, ' SwitchApps
			&HE117, ' Sync
			&HE1DF, ' SyncFolder
			&HE1CB, ' Tag
			&HE1D2, ' Target
			&HE1E8, ' ThreeBars
			&HE1E3, ' TouchPointer
			&HE12C, ' Trim
			&HE1E7, ' TwoBars
			&HE11E, ' TwoPage
			&HE19A, ' Underline
			&HE10E, ' Undo
			&HE195, ' UnFavorite
			&HE196, ' UnPin
			&HE1DD, ' UnSyncFolder
			&HE110, ' Up
			&HE11C, ' Upload
			&HE116, ' Video
			&HE13B, ' VideoChat
			&HE18B, ' View
			&HE138, ' ViewAll
			&HE15D, ' Volume
			&HE156, ' WebCam
			&HE128, ' World
			-1, ' XboxOneConsole
			&HE1E5, ' ZeroBars
			&HE1A3, ' Zoom
			&HE12E, ' ZoomIn
			&HE1A4 ' ZoomOut
		}

		''' <summary>
		''' Specifies the name of the font family associated with this provider.
		''' </summary>
		Friend Const FontName As String = "Segoe UI Symbol"

		''' <summary>
		''' Initializes a new instance of the <see cref="SegoeUISymbolGlyphProvider"/> class.
		''' </summary>
		Public Sub New()
			MyBase.New(FontName, CodePoints)
		End Sub

	End Class

End Namespace
