Imports System.ComponentModel
Imports System.Globalization

Public Class Form1
    Private ReadOnly daftarBarang As New BindingList(Of BarangElektronik)()
    Private ReadOnly sumberBarang As New BindingSource()
    Private ReadOnly txtNama As New TextBox()
    Private ReadOnly txtKategori As New TextBox()
    Private ReadOnly txtStok As New TextBox()
    Private ReadOnly txtHarga As New TextBox()
    Private ReadOnly txtCari As New TextBox()
    Private ReadOnly tabelBarang As New DataGridView()
    Private ReadOnly lblJumlah As New Label()
    Private ReadOnly daftarKeranjang As New BindingList(Of ItemKeranjang)()
    Private ReadOnly sumberKeranjang As New BindingSource()
    Private ReadOnly cmbBarangKasir As New ComboBox()
    Private ReadOnly numJumlahKasir As New NumericUpDown()
    Private ReadOnly tabelKeranjang As New DataGridView()
    Private ReadOnly lblTotalKasir As New Label()
    Private barangDipilih As BarangElektronik

    Public Sub New()
        InitializeComponent()
        Button1.Dispose()
        Controls.Clear()
        BangunAntarmuka()
    End Sub

    Private Sub BangunAntarmuka()
        Text = "Inventaris Elektronik"
        StartPosition = FormStartPosition.CenterScreen
        ClientSize = New Size(1180, 740)
        MinimumSize = New Size(980, 640)
        BackColor = Color.FromArgb(245, 247, 250)
        Font = New Font("Segoe UI", 9.0F)

        Dim tataLetak As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 2,
            .BackColor = BackColor
        }
        tataLetak.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 320.0F))
        tataLetak.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tataLetak.RowStyles.Add(New RowStyle(SizeType.Absolute, 112.0F))
        tataLetak.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        Dim header As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.FromArgb(25, 43, 71)}
        Dim judul As New Label With {
            .Text = "Inventaris Elektronik",
            .AutoSize = True,
            .Location = New Point(28, 22),
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 21.0F, FontStyle.Bold)
        }
        Dim subjudul As New Label With {
            .Text = "Kelola stok dan harga barang dengan mudah",
            .AutoSize = True,
            .Location = New Point(31, 67),
            .ForeColor = Color.FromArgb(198, 211, 229),
            .Font = New Font("Segoe UI", 10.0F)
        }
        header.Controls.Add(judul)
        header.Controls.Add(subjudul)

        Dim panelForm As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White}
        Dim judulForm As New Label With {
            .Text = "Data Barang",
            .AutoSize = True,
            .Location = New Point(24, 22),
            .ForeColor = Color.FromArgb(25, 43, 71),
            .Font = New Font("Segoe UI", 15.0F, FontStyle.Bold)
        }
        panelForm.Controls.Add(judulForm)
        TambahInput(panelForm, "Nama barang", txtNama, 67)
        TambahInput(panelForm, "Kategori", txtKategori, 139)
        TambahInput(panelForm, "Stok", txtStok, 211)
        TambahInput(panelForm, "Harga (Rp)", txtHarga, 283)

        Dim tombolTambah As Button = BuatTombol("Tambah", Color.FromArgb(34, 111, 84), Color.White)
        tombolTambah.Location = New Point(24, 365)
        tombolTambah.Size = New Size(130, 40)
        AddHandler tombolTambah.Click, AddressOf TambahBarang

        Dim tombolUbah As Button = BuatTombol("Ubah", Color.FromArgb(41, 98, 160), Color.White)
        tombolUbah.Location = New Point(166, 365)
        tombolUbah.Size = New Size(130, 40)
        AddHandler tombolUbah.Click, AddressOf UbahBarang

        Dim tombolHapus As Button = BuatTombol("Hapus", Color.FromArgb(183, 59, 59), Color.White)
        tombolHapus.Location = New Point(24, 414)
        tombolHapus.Size = New Size(130, 40)
        AddHandler tombolHapus.Click, AddressOf HapusBarang

        Dim tombolBersihkan As Button = BuatTombol("Bersihkan", Color.FromArgb(230, 234, 240), Color.FromArgb(45, 55, 72))
        tombolBersihkan.Location = New Point(166, 414)
        tombolBersihkan.Size = New Size(130, 40)
        AddHandler tombolBersihkan.Click, AddressOf BersihkanInput

        Dim catatan As New Label With {
            .Text = "Pilih baris pada tabel untuk mengubah atau menghapus barang.",
            .Location = New Point(24, 475),
            .Size = New Size(272, 54),
            .ForeColor = Color.FromArgb(105, 117, 132)
        }
        panelForm.Controls.AddRange(New Control() {tombolTambah, tombolUbah, tombolHapus, tombolBersihkan, catatan})

        SiapkanTabel()
        sumberBarang.DataSource = daftarBarang
        tabelBarang.DataSource = sumberBarang
        AddHandler tabelBarang.SelectionChanged, AddressOf PilihBarang

        Dim panelDaftar As New Panel With {.Dock = DockStyle.Fill, .Padding = New Padding(22, 18, 22, 18), .BackColor = Color.FromArgb(245, 247, 250)}
        Dim tataLetakDaftar As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2, .BackColor = Color.Transparent}
        tataLetakDaftar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tataLetakDaftar.RowStyles.Add(New RowStyle(SizeType.Absolute, 58.0F))
        tataLetakDaftar.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        Dim toolbar As New Panel With {.Dock = DockStyle.Fill}
        Dim judulDaftar As New Label With {
            .Text = "Daftar Stok",
            .AutoSize = True,
            .Location = New Point(0, 17),
            .ForeColor = Color.FromArgb(25, 43, 71),
            .Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        }
        lblJumlah.AutoSize = True
        lblJumlah.Location = New Point(128, 22)
        lblJumlah.ForeColor = Color.FromArgb(105, 117, 132)
        txtCari.PlaceholderText = "Cari nama atau kategori..."
        txtCari.Size = New Size(280, 30)
        txtCari.Location = New Point(350, 13)
        txtCari.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        txtCari.BorderStyle = BorderStyle.FixedSingle
        AddHandler txtCari.TextChanged, AddressOf TerapkanPencarian
        toolbar.Controls.AddRange(New Control() {judulDaftar, lblJumlah, txtCari})

        tataLetakDaftar.Controls.Add(toolbar, 0, 0)
        tataLetakDaftar.Controls.Add(tabelBarang, 0, 1)
        panelDaftar.Controls.Add(tataLetakDaftar)
        tataLetak.Controls.Add(header, 0, 0)
        tataLetak.SetColumnSpan(header, 2)
        tataLetak.Controls.Add(panelForm, 0, 1)
        tataLetak.Controls.Add(panelDaftar, 1, 1)
        Dim tabInventaris As New TabPage("Inventaris") With {.BackColor = BackColor}
        Dim tabKasir As New TabPage("Kasir") With {.BackColor = BackColor}
        Dim tabLogin As New TabPage("Login") With {.BackColor = BackColor}
        Dim tabPetunjuk As New TabPage("Petunjuk") With {.BackColor = BackColor}
        tabInventaris.Controls.Add(tataLetak)
        tabKasir.Controls.Add(BuatHalamanKasir())
        tabLogin.Controls.Add(BuatHalamanLogin())
        tabPetunjuk.Controls.Add(BuatHalamanPetunjuk())

        Dim menuTab As New TabControl With {.Dock = DockStyle.Fill, .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)}
        menuTab.TabPages.AddRange(New TabPage() {tabInventaris, tabKasir, tabLogin, tabPetunjuk})
        Controls.Add(menuTab)
        PerbaruiJumlah()
    End Sub

    Private Function BuatHalamanKasir() As Control
        Dim halaman As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .Padding = New Padding(28),
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Color.FromArgb(245, 247, 250)
        }
        halaman.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        halaman.RowStyles.Add(New RowStyle(SizeType.Absolute, 72.0F))
        halaman.RowStyles.Add(New RowStyle(SizeType.Absolute, 64.0F))
        halaman.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        Dim judul As New Label With {
            .Text = "Kasir",
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleLeft,
            .ForeColor = Color.FromArgb(25, 43, 71),
            .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
        }
        Dim panelAksi As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .WrapContents = False, .Padding = New Padding(0, 8, 0, 0)}
        cmbBarangKasir.DropDownStyle = ComboBoxStyle.DropDownList
        cmbBarangKasir.Width = 300
        cmbBarangKasir.DataSource = daftarBarang
        cmbBarangKasir.DisplayMember = NameOf(BarangElektronik.Nama)
        numJumlahKasir.Minimum = 1
        numJumlahKasir.Maximum = 100000
        numJumlahKasir.Value = 1
        numJumlahKasir.Width = 90
        numJumlahKasir.Margin = New Padding(12, 4, 12, 4)

        Dim tombolTambahKeKeranjang As Button = BuatTombol("Tambah ke keranjang", Color.FromArgb(41, 98, 160), Color.White)
        tombolTambahKeKeranjang.Size = New Size(190, 36)
        AddHandler tombolTambahKeKeranjang.Click, AddressOf TambahKeKeranjang
        Dim tombolBayar As Button = BuatTombol("Selesaikan transaksi", Color.FromArgb(34, 111, 84), Color.White)
        tombolBayar.Size = New Size(190, 36)
        AddHandler tombolBayar.Click, AddressOf SelesaikanTransaksi
        panelAksi.Controls.AddRange(New Control() {cmbBarangKasir, numJumlahKasir, tombolTambahKeKeranjang, tombolBayar})

        tabelKeranjang.Dock = DockStyle.Fill
        tabelKeranjang.ReadOnly = True
        tabelKeranjang.AllowUserToAddRows = False
        tabelKeranjang.AllowUserToDeleteRows = False
        tabelKeranjang.AutoGenerateColumns = False
        tabelKeranjang.RowHeadersVisible = False
        tabelKeranjang.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        tabelKeranjang.BackgroundColor = Color.White
        tabelKeranjang.Columns.AddRange(New DataGridViewColumn() {
            New DataGridViewTextBoxColumn With {.DataPropertyName = NameOf(ItemKeranjang.Nama), .HeaderText = "Barang", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill},
            New DataGridViewTextBoxColumn With {.DataPropertyName = NameOf(ItemKeranjang.Jumlah), .HeaderText = "Jumlah", .Width = 100},
            New DataGridViewTextBoxColumn With {.DataPropertyName = NameOf(ItemKeranjang.HargaSatuan), .HeaderText = "Harga Satuan", .Width = 180},
            New DataGridViewTextBoxColumn With {.DataPropertyName = NameOf(ItemKeranjang.Subtotal), .HeaderText = "Subtotal", .Width = 180}
        })
        tabelKeranjang.Columns(2).DefaultCellStyle.Format = """Rp ""#,##0"
        tabelKeranjang.Columns(3).DefaultCellStyle.Format = """Rp ""#,##0"
        sumberKeranjang.DataSource = daftarKeranjang
        tabelKeranjang.DataSource = sumberKeranjang

        Dim panelDaftar As New Panel With {.Dock = DockStyle.Fill}
        panelDaftar.Controls.Add(tabelKeranjang)
        lblTotalKasir.Dock = DockStyle.Bottom
        lblTotalKasir.Height = 54
        lblTotalKasir.TextAlign = ContentAlignment.MiddleRight
        lblTotalKasir.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblTotalKasir.ForeColor = Color.FromArgb(25, 43, 71)
        panelDaftar.Controls.Add(lblTotalKasir)
        tabelKeranjang.BringToFront()

        halaman.Controls.Add(judul, 0, 0)
        halaman.Controls.Add(panelAksi, 0, 1)
        halaman.Controls.Add(panelDaftar, 0, 2)
        PerbaruiTotalKasir()
        Return halaman
    End Function

    Private Function BuatHalamanLogin() As Control
        Dim halaman As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.FromArgb(245, 247, 250)}
        Dim kartu As New Panel With {.Size = New Size(420, 390), .BackColor = Color.White}
        Dim judul As New Label With {
            .Text = "Masuk",
            .Location = New Point(34, 28),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(25, 43, 71)
        }
        Dim keterangan As New Label With {
            .Text = "Masukkan akun Anda untuk melanjutkan.",
            .Location = New Point(36, 76),
            .AutoSize = True,
            .ForeColor = Color.FromArgb(105, 117, 132)
        }
        Dim txtUsername As New TextBox With {.Location = New Point(36, 132), .Size = New Size(348, 32), .PlaceholderText = "Nama pengguna"}
        Dim txtPassword As New TextBox With {.Location = New Point(36, 184), .Size = New Size(348, 32), .PlaceholderText = "Kata sandi", .UseSystemPasswordChar = True}
        Dim tombolMasuk As Button = BuatTombol("Masuk", Color.FromArgb(41, 98, 160), Color.White)
        tombolMasuk.Location = New Point(36, 244)
        tombolMasuk.Size = New Size(348, 42)
        AddHandler tombolMasuk.Click,
            Sub(sender, e)
                MessageBox.Show(halaman, "Fitur autentikasi belum dikonfigurasi. Belum ada akun yang dapat digunakan.", "Login belum tersedia", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Sub
        Dim catatan As New Label With {
            .Text = "Login ditampilkan sebagai antarmuka. Pengelolaan akun dan autentikasi belum diaktifkan.",
            .Location = New Point(36, 305),
            .Size = New Size(348, 55),
            .ForeColor = Color.FromArgb(105, 117, 132)
        }
        kartu.Controls.AddRange(New Control() {judul, keterangan, txtUsername, txtPassword, tombolMasuk, catatan})
        halaman.Controls.Add(kartu)
        AddHandler halaman.Resize,
            Sub(sender, e)
                kartu.Location = New Point((halaman.ClientSize.Width - kartu.Width) \ 2, (halaman.ClientSize.Height - kartu.Height) \ 2)
            End Sub
        Return halaman
    End Function

    Private Function BuatHalamanPetunjuk() As Control
        Dim halaman As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = Color.FromArgb(245, 247, 250), .Padding = New Padding(36)}
        Dim judul As New Label With {
            .Text = "Petunjuk Penggunaan",
            .Location = New Point(36, 32),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(25, 43, 71)
        }
        Dim isi As New Label With {
            .Text = "INVENTARIS" & Environment.NewLine &
                "Isi nama, kategori, stok, dan harga barang, lalu pilih Tambah. Pilih baris untuk mengubah atau menghapus barang." & Environment.NewLine & Environment.NewLine &
                "KASIR" & Environment.NewLine &
                "Pilih barang dan jumlahnya, lalu Tambah ke keranjang. Pilih Selesaikan transaksi untuk mengurangi stok." & Environment.NewLine & Environment.NewLine &
                "LOGIN" & Environment.NewLine &
                "Halaman login saat ini hanya berupa antarmuka. Autentikasi dan akun belum dikonfigurasi." & Environment.NewLine & Environment.NewLine &
                "Catatan: data barang dan transaksi hanya tersedia selama aplikasi berjalan.",
            .Location = New Point(38, 94),
            .Size = New Size(760, 260),
            .Font = New Font("Segoe UI", 11.0F),
            .ForeColor = Color.FromArgb(63, 74, 91)
        }
        halaman.Controls.AddRange(New Control() {judul, isi})
        Return halaman
    End Function

    Private Sub TambahKeKeranjang(sender As Object, e As EventArgs)
        Dim barang As BarangElektronik = TryCast(cmbBarangKasir.SelectedItem, BarangElektronik)
        If barang Is Nothing Then
            MessageBox.Show(Me, "Tambahkan barang di menu Inventaris terlebih dahulu.", "Tidak ada barang", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim jumlah As Integer = Decimal.ToInt32(numJumlahKasir.Value)
        Dim itemAda As ItemKeranjang = daftarKeranjang.FirstOrDefault(Function(item) item.Barang Is barang)
        Dim jumlahDiKeranjang As Integer = If(itemAda Is Nothing, 0, itemAda.Jumlah)
        If jumlah > barang.Stok - jumlahDiKeranjang Then
            MessageBox.Show(Me, "Jumlah melebihi stok yang tersedia.", "Stok tidak cukup", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If itemAda Is Nothing Then
            daftarKeranjang.Add(New ItemKeranjang With {.Barang = barang, .Jumlah = jumlah})
        Else
            itemAda.Jumlah += jumlah
        End If
        sumberKeranjang.ResetBindings(False)
        PerbaruiTotalKasir()
    End Sub

    Private Sub SelesaikanTransaksi(sender As Object, e As EventArgs)
        If daftarKeranjang.Count = 0 Then
            MessageBox.Show(Me, "Keranjang masih kosong.", "Tidak ada transaksi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If MessageBox.Show(Me, "Selesaikan transaksi dengan total " & lblTotalKasir.Text.Replace("Total: ", "") & "?", "Konfirmasi transaksi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

        For Each item As ItemKeranjang In daftarKeranjang
            If item.Jumlah > item.Barang.Stok Then
                MessageBox.Show(Me, "Stok " & item.Barang.Nama & " berubah dan tidak mencukupi. Periksa keranjang.", "Stok tidak cukup", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
        Next
        For Each item As ItemKeranjang In daftarKeranjang
            item.Barang.Stok -= item.Jumlah
        Next
        sumberBarang.ResetBindings(False)
        daftarKeranjang.Clear()
        sumberKeranjang.ResetBindings(False)
        PerbaruiTotalKasir()
        MessageBox.Show(Me, "Transaksi selesai.", "Kasir", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub PerbaruiTotalKasir()
        Dim total As Decimal = daftarKeranjang.Sum(Function(item) item.Subtotal)
        lblTotalKasir.Text = "Total: " & total.ToString("C0", CultureInfo.GetCultureInfo("id-ID"))
    End Sub

    Private Class ItemKeranjang
        Public Property Barang As BarangElektronik
        Public Property Jumlah As Integer
        Public ReadOnly Property Nama As String
            Get
                Return Barang.Nama
            End Get
        End Property
        Public ReadOnly Property HargaSatuan As Decimal
            Get
                Return Barang.Harga
            End Get
        End Property
        Public ReadOnly Property Subtotal As Decimal
            Get
                Return Barang.Harga * Jumlah
            End Get
        End Property
    End Class

    Private Sub TambahInput(parent As Control, judul As String, input As TextBox, posisiY As Integer)
        Dim label As New Label With {
            .Text = judul,
            .AutoSize = True,
            .Location = New Point(24, posisiY),
            .ForeColor = Color.FromArgb(63, 74, 91),
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        }
        input.Location = New Point(24, posisiY + 23)
        input.Size = New Size(272, 32)
        input.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        input.BorderStyle = BorderStyle.FixedSingle
        input.Font = New Font("Segoe UI", 10.0F)
        parent.Controls.Add(label)
        parent.Controls.Add(input)
    End Sub

    Private Function BuatTombol(teks As String, warnaLatar As Color, warnaTeks As Color) As Button
        Return New Button With {
            .Text = teks,
            .BackColor = warnaLatar,
            .ForeColor = warnaTeks,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .Cursor = Cursors.Hand,
            .UseVisualStyleBackColor = False
        }
    End Function

    Private Sub SiapkanTabel()
        tabelBarang.Dock = DockStyle.Fill
        tabelBarang.BackgroundColor = Color.White
        tabelBarang.BorderStyle = BorderStyle.None
        tabelBarang.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        tabelBarang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        tabelBarang.EnableHeadersVisualStyles = False
        tabelBarang.ColumnHeadersHeight = 42
        tabelBarang.RowTemplate.Height = 38
        tabelBarang.ReadOnly = True
        tabelBarang.AllowUserToAddRows = False
        tabelBarang.AllowUserToDeleteRows = False
        tabelBarang.AllowUserToResizeRows = False
        tabelBarang.MultiSelect = False
        tabelBarang.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        tabelBarang.AutoGenerateColumns = False
        tabelBarang.RowHeadersVisible = False
        tabelBarang.ColumnHeadersDefaultCellStyle = New DataGridViewCellStyle With {
            .BackColor = Color.FromArgb(38, 58, 88),
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .SelectionBackColor = Color.FromArgb(38, 58, 88),
            .SelectionForeColor = Color.White
        }
        tabelBarang.DefaultCellStyle = New DataGridViewCellStyle With {
            .BackColor = Color.White,
            .ForeColor = Color.FromArgb(45, 55, 72),
            .SelectionBackColor = Color.FromArgb(222, 235, 250),
            .SelectionForeColor = Color.FromArgb(25, 43, 71),
            .Padding = New Padding(8, 0, 8, 0)
        }
        tabelBarang.AlternatingRowsDefaultCellStyle = New DataGridViewCellStyle With {.BackColor = Color.FromArgb(248, 250, 252)}
        tabelBarang.Columns.AddRange(New DataGridViewColumn() {
            New DataGridViewTextBoxColumn With {.DataPropertyName = NameOf(BarangElektronik.Nama), .HeaderText = "Nama Barang", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, .FillWeight = 42.0F},
            New DataGridViewTextBoxColumn With {.DataPropertyName = NameOf(BarangElektronik.Kategori), .HeaderText = "Kategori", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, .FillWeight = 25.0F},
            New DataGridViewTextBoxColumn With {.DataPropertyName = NameOf(BarangElektronik.Stok), .HeaderText = "Stok", .Width = 80, .AutoSizeMode = DataGridViewAutoSizeColumnMode.None},
            New DataGridViewTextBoxColumn With {.DataPropertyName = NameOf(BarangElektronik.Harga), .HeaderText = "Harga", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, .FillWeight = 33.0F}
        })
        tabelBarang.Columns(3).DefaultCellStyle.Format = """Rp ""#,##0"
        tabelBarang.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
    End Sub

    Private Sub TambahBarang(sender As Object, e As EventArgs)
        Dim stok As Integer
        Dim harga As Decimal
        If Not BacaInput(stok, harga) Then Return

        daftarBarang.Add(New BarangElektronik With {
            .Nama = txtNama.Text.Trim(),
            .Kategori = txtKategori.Text.Trim(),
            .Stok = stok,
            .Harga = harga
        })
        TerapkanPencarian(Nothing, EventArgs.Empty)
    End Sub

    Private Sub UbahBarang(sender As Object, e As EventArgs)
        If barangDipilih Is Nothing OrElse Not daftarBarang.Contains(barangDipilih) Then
            MessageBox.Show(Me, "Pilih barang yang ingin diubah pada tabel.", "Barang belum dipilih", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim stok As Integer
        Dim harga As Decimal
        If Not BacaInput(stok, harga) Then Return

        barangDipilih.Nama = txtNama.Text.Trim()
        barangDipilih.Kategori = txtKategori.Text.Trim()
        barangDipilih.Stok = stok
        barangDipilih.Harga = harga
        sumberBarang.ResetBindings(False)
        TerapkanPencarian(Nothing, EventArgs.Empty)
    End Sub

    Private Sub HapusBarang(sender As Object, e As EventArgs)
        If barangDipilih Is Nothing OrElse Not daftarBarang.Contains(barangDipilih) Then
            MessageBox.Show(Me, "Pilih barang yang ingin dihapus pada tabel.", "Barang belum dipilih", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show(Me, "Hapus " & barangDipilih.Nama & " dari daftar stok?", "Konfirmasi hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        daftarBarang.Remove(barangDipilih)
        TerapkanPencarian(Nothing, EventArgs.Empty)
    End Sub

    Private Function BacaInput(ByRef stok As Integer, ByRef harga As Decimal) As Boolean
        If String.IsNullOrWhiteSpace(txtNama.Text) OrElse String.IsNullOrWhiteSpace(txtKategori.Text) Then
            MessageBox.Show(Me, "Nama barang dan kategori wajib diisi.", "Periksa input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If Not Integer.TryParse(txtStok.Text.Trim(), stok) OrElse stok < 0 Then
            MessageBox.Show(Me, "Stok harus berupa bilangan bulat nol atau lebih.", "Periksa stok", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtStok.Focus()
            Return False
        End If
        If Not Decimal.TryParse(txtHarga.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, harga) OrElse harga < 0D Then
            MessageBox.Show(Me, "Harga harus berupa angka nol atau lebih.", "Periksa harga", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHarga.Focus()
            Return False
        End If
        Return True
    End Function

    Private Sub PilihBarang(sender As Object, e As EventArgs)
        If tabelBarang.CurrentRow Is Nothing OrElse Not tabelBarang.CurrentRow.Visible Then Return
        barangDipilih = TryCast(tabelBarang.CurrentRow.DataBoundItem, BarangElektronik)
        If barangDipilih Is Nothing Then Return
        txtNama.Text = barangDipilih.Nama
        txtKategori.Text = barangDipilih.Kategori
        txtStok.Text = barangDipilih.Stok.ToString(CultureInfo.CurrentCulture)
        txtHarga.Text = barangDipilih.Harga.ToString("0.##", CultureInfo.CurrentCulture)
    End Sub

    Private Sub TerapkanPencarian(sender As Object, e As EventArgs)
        Dim kataKunci As String = txtCari.Text.Trim()
        tabelBarang.ClearSelection()
        tabelBarang.CurrentCell = Nothing
        barangDipilih = Nothing
        For Each baris As DataGridViewRow In tabelBarang.Rows
            Dim barang As BarangElektronik = TryCast(baris.DataBoundItem, BarangElektronik)
            If barang Is Nothing Then Continue For
            baris.Visible = String.IsNullOrEmpty(kataKunci) OrElse
                barang.Nama.IndexOf(kataKunci, StringComparison.CurrentCultureIgnoreCase) >= 0 OrElse
                barang.Kategori.IndexOf(kataKunci, StringComparison.CurrentCultureIgnoreCase) >= 0
        Next
        BersihkanInput(Nothing, EventArgs.Empty)
        PerbaruiJumlah()
    End Sub

    Private Sub BersihkanInput(sender As Object, e As EventArgs)
        barangDipilih = Nothing
        txtNama.Clear()
        txtKategori.Clear()
        txtStok.Clear()
        txtHarga.Clear()
    End Sub

    Private Sub PerbaruiJumlah()
        lblJumlah.Text = daftarBarang.Count.ToString(CultureInfo.CurrentCulture) & " barang"
    End Sub

    Private Class BarangElektronik
        Public Property Nama As String = String.Empty
        Public Property Kategori As String = String.Empty
        Public Property Stok As Integer
        Public Property Harga As Decimal
    End Class
End Class
