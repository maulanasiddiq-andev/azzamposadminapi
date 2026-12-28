using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AzposAdminApi.Migrations.AzPosDB
{
    /// <inheritdoc />
    public partial class WilayahPelanggan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GroupPelanggan",
                columns: table => new
                {
                    GroupPelangganId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    Kode = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    IsKonsinyasi = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupPelanggan", x => x.GroupPelangganId);
                });

            migrationBuilder.CreateTable(
                name: "Jabatan",
                columns: table => new
                {
                    JabatanId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    Kode = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    TanggungJawab = table.Column<string>(type: "text", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jabatan", x => x.JabatanId);
                });

            migrationBuilder.CreateTable(
                name: "Jenis",
                columns: table => new
                {
                    JenisId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    Kode = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    IsShowExpiredDate = table.Column<bool>(type: "boolean", nullable: false),
                    IsShowVarian = table.Column<bool>(type: "boolean", nullable: false),
                    IsShowUkuran = table.Column<bool>(type: "boolean", nullable: false),
                    IsShowWarna = table.Column<bool>(type: "boolean", nullable: false),
                    IsShowBerat = table.Column<bool>(type: "boolean", nullable: false),
                    IsShowTinggi = table.Column<bool>(type: "boolean", nullable: false),
                    IsShowPanjang = table.Column<bool>(type: "boolean", nullable: false),
                    IsShowLebar = table.Column<bool>(type: "boolean", nullable: false),
                    IsShowPomTR = table.Column<bool>(type: "boolean", nullable: false),
                    IsShowKenaPajak = table.Column<bool>(type: "boolean", nullable: false),
                    IsShowJualOnline = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jenis", x => x.JenisId);
                });

            migrationBuilder.CreateTable(
                name: "JenisAkun",
                columns: table => new
                {
                    JenisAkunId = table.Column<string>(type: "text", nullable: false),
                    KodeAwal = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    KodeConstant = table.Column<string>(type: "text", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JenisAkun", x => x.JenisAkunId);
                });

            migrationBuilder.CreateTable(
                name: "KategoriAkun",
                columns: table => new
                {
                    KategoriAkunId = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    Tipe = table.Column<string>(type: "text", nullable: false),
                    Debit = table.Column<string>(type: "text", nullable: false),
                    Kredit = table.Column<string>(type: "text", nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KategoriAkun", x => x.KategoriAkunId);
                });

            migrationBuilder.CreateTable(
                name: "Kurir",
                columns: table => new
                {
                    KurirId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    Kode = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    IsMain = table.Column<bool>(type: "boolean", nullable: false),
                    Telepon = table.Column<string>(type: "text", nullable: true),
                    NoHP = table.Column<string>(type: "text", nullable: true),
                    KontakPerson = table.Column<string>(type: "text", nullable: true),
                    IsAggregator = table.Column<bool>(type: "boolean", nullable: false),
                    AggregatorId = table.Column<string>(type: "text", nullable: true),
                    NamaAggregator = table.Column<string>(type: "text", nullable: true),
                    Gambar = table.Column<string>(type: "text", nullable: true),
                    KodeKurirAggregator = table.Column<string>(type: "text", nullable: true),
                    Service = table.Column<string>(type: "text", nullable: true),
                    FeeCOD = table.Column<decimal>(type: "numeric", nullable: true),
                    FeeCODPersentase = table.Column<int>(type: "integer", nullable: true),
                    ReturFee = table.Column<decimal>(type: "numeric", nullable: true),
                    ReturFeePersentase = table.Column<int>(type: "integer", nullable: true),
                    Diskon = table.Column<decimal>(type: "numeric", nullable: true),
                    DiskonPersentase = table.Column<int>(type: "integer", nullable: true),
                    PembulatanKeAtasMinGram = table.Column<int>(type: "integer", nullable: true),
                    IsAutoPickup = table.Column<bool>(type: "boolean", nullable: false),
                    JamPickup = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    KirimByAggregator = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kurir", x => x.KurirId);
                });

            migrationBuilder.CreateTable(
                name: "Merek",
                columns: table => new
                {
                    MerekId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    Kode = table.Column<string>(type: "text", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Merek", x => x.MerekId);
                });

            migrationBuilder.CreateTable(
                name: "Pajak",
                columns: table => new
                {
                    PajakId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    Kode = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    Persentase = table.Column<int>(type: "integer", nullable: false),
                    Pemotongan = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pajak", x => x.PajakId);
                });

            migrationBuilder.CreateTable(
                name: "Role",
                columns: table => new
                {
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Role", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "RoleModul",
                columns: table => new
                {
                    RoleModulId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    RoleName = table.Column<string>(type: "text", nullable: false),
                    Group = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Modul = table.Column<string>(type: "text", nullable: false),
                    GroupModul = table.Column<string>(type: "text", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleModul", x => x.RoleModulId);
                });

            migrationBuilder.CreateTable(
                name: "Satuan",
                columns: table => new
                {
                    SatuanId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    Kode = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Satuan", x => x.SatuanId);
                });

            migrationBuilder.CreateTable(
                name: "Tenant",
                columns: table => new
                {
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    Kode = table.Column<string>(type: "text", nullable: false),
                    SubDomain = table.Column<string>(type: "text", nullable: false),
                    FullDomain = table.Column<string>(type: "text", nullable: false),
                    Alamat = table.Column<string>(type: "text", nullable: true),
                    Telepon = table.Column<string>(type: "text", nullable: false),
                    NoHP = table.Column<string>(type: "text", nullable: false),
                    NoWA = table.Column<string>(type: "text", nullable: true),
                    NoRekening = table.Column<string>(type: "text", nullable: true),
                    UserTelegram = table.Column<string>(type: "text", nullable: true),
                    KontakPerson = table.Column<string>(type: "text", nullable: true),
                    HeaderLaporan = table.Column<string>(type: "text", nullable: true),
                    Logo = table.Column<string>(type: "text", nullable: true),
                    NPWP = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true),
                    UseBisaDikirim = table.Column<bool>(type: "boolean", nullable: false),
                    UseProsesStokOpname = table.Column<bool>(type: "boolean", nullable: false),
                    UseSalesChannel = table.Column<bool>(type: "boolean", nullable: false),
                    JoinDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TelegramChatId = table.Column<string>(type: "text", nullable: true),
                    TelegramBotId = table.Column<string>(type: "text", nullable: true),
                    IsUseShipdeo = table.Column<bool>(type: "boolean", nullable: false),
                    Timezone = table.Column<string>(type: "text", nullable: true),
                    FooterPrintKasir = table.Column<string>(type: "text", nullable: true),
                    IsShowLogoHeaderPrintKasir = table.Column<bool>(type: "boolean", nullable: false),
                    IsShowLogoHeaderPrintLaporan = table.Column<bool>(type: "boolean", nullable: false),
                    IsShowNoHpInvoice = table.Column<bool>(type: "boolean", nullable: false),
                    IsShowNoWaInvoice = table.Column<bool>(type: "boolean", nullable: false),
                    AllowVisitGeoMismatch = table.Column<bool>(type: "boolean", nullable: false),
                    VisitRadiusInMeter = table.Column<double>(type: "double precision", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tenant", x => x.TenantId);
                });

            migrationBuilder.CreateTable(
                name: "TipePelanggan",
                columns: table => new
                {
                    TipePelangganId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    Kode = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipePelanggan", x => x.TipePelangganId);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    Username = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    HashPassword = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: true),
                    LastAccessDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: true),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: true),
                    Phone = table.Column<string>(type: "text", nullable: true),
                    PhoneConfirmed = table.Column<bool>(type: "boolean", nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: true),
                    TelegramChatId = table.Column<string>(type: "text", nullable: true),
                    IsUseTelegramForLogin = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Wilayah",
                columns: table => new
                {
                    WilayahId = table.Column<string>(type: "text", nullable: false),
                    Kode = table.Column<string>(type: "text", nullable: true),
                    KodeProvinsi = table.Column<string>(type: "text", nullable: true),
                    KodeKabupatenKota = table.Column<string>(type: "text", nullable: true),
                    KodeKecamatan = table.Column<string>(type: "text", nullable: true),
                    KodeKelurahan = table.Column<string>(type: "text", nullable: true),
                    Provinsi = table.Column<string>(type: "text", nullable: true),
                    KabupatenKota = table.Column<string>(type: "text", nullable: true),
                    Kecamatan = table.Column<string>(type: "text", nullable: true),
                    Kelurahan = table.Column<string>(type: "text", nullable: true),
                    KodePos = table.Column<string>(type: "text", nullable: true),
                    Negara = table.Column<string>(type: "text", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wilayah", x => x.WilayahId);
                });

            migrationBuilder.CreateTable(
                name: "Coa",
                columns: table => new
                {
                    CoaId = table.Column<string>(type: "text", nullable: false),
                    NamaAkun = table.Column<string>(type: "text", nullable: false),
                    NomorAkun = table.Column<string>(type: "text", nullable: false),
                    KategoriAkunId = table.Column<string>(type: "text", nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Coa", x => x.CoaId);
                    table.ForeignKey(
                        name: "FK_Coa_KategoriAkun_KategoriAkunId",
                        column: x => x.KategoriAkunId,
                        principalTable: "KategoriAkun",
                        principalColumn: "KategoriAkunId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TenantConfig",
                columns: table => new
                {
                    TenantConfigId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    BotUserId = table.Column<string>(type: "text", nullable: true),
                    UkuranKertasAlamatPengiriman = table.Column<string>(type: "text", nullable: false),
                    UkuranKertasLabelPengiriman = table.Column<string>(type: "text", nullable: false),
                    UkuranKertasPesananPenjualan = table.Column<string>(type: "text", nullable: false),
                    UkuranKertasInvoicePenjualan = table.Column<string>(type: "text", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TenantConfig", x => x.TenantConfigId);
                    table.ForeignKey(
                        name: "FK_TenantConfig_Tenant_TenantId",
                        column: x => x.TenantId,
                        principalTable: "Tenant",
                        principalColumn: "TenantId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserNotifikasi",
                columns: table => new
                {
                    UserNotifikasiId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    NotifikasiPesananPenjualan = table.Column<bool>(type: "boolean", nullable: false),
                    NotifikasiPembayaranPenjualan = table.Column<bool>(type: "boolean", nullable: false),
                    NotifikasiMenungguVerifikasiPembayaranPenjualan = table.Column<bool>(type: "boolean", nullable: false),
                    NotifikasiPembayaranPenjualanDiverifikasi = table.Column<bool>(type: "boolean", nullable: false),
                    NotifikasiMulaiPengemasanPenjualan = table.Column<bool>(type: "boolean", nullable: false),
                    NotifikasiSudahDikemasPenjualan = table.Column<bool>(type: "boolean", nullable: false),
                    NotifikasiSedangDikirimPenjualan = table.Column<bool>(type: "boolean", nullable: false),
                    NotifikasiTerkirimPenjualan = table.Column<bool>(type: "boolean", nullable: false),
                    NotifikasiCancelPenjualan = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserNotifikasi", x => x.UserNotifikasiId);
                    table.ForeignKey(
                        name: "FK_UserNotifikasi_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRole",
                columns: table => new
                {
                    UserRoleId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    Username = table.Column<string>(type: "text", nullable: false),
                    Rolename = table.Column<string>(type: "text", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRole", x => x.UserRoleId);
                    table.ForeignKey(
                        name: "FK_UserRole_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Role",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRole_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Gudang",
                columns: table => new
                {
                    GudangId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    WilayahId = table.Column<string>(type: "text", nullable: true),
                    Kode = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    Alamat = table.Column<string>(type: "text", nullable: false),
                    Telepon = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: true),
                    IsMain = table.Column<bool>(type: "boolean", nullable: false),
                    IsKonsinyasi = table.Column<bool>(type: "boolean", nullable: false),
                    PersonInCharge = table.Column<string>(type: "text", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gudang", x => x.GudangId);
                    table.ForeignKey(
                        name: "FK_Gudang_Wilayah_WilayahId",
                        column: x => x.WilayahId,
                        principalTable: "Wilayah",
                        principalColumn: "WilayahId");
                });

            migrationBuilder.CreateTable(
                name: "Supplier",
                columns: table => new
                {
                    SupplierId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    WilayahId = table.Column<string>(type: "text", nullable: true),
                    Kode = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    Alamat = table.Column<string>(type: "text", nullable: false),
                    Telepon = table.Column<string>(type: "text", nullable: true),
                    NoHp = table.Column<string>(type: "text", nullable: true),
                    KontakPerson = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true),
                    NamaBank = table.Column<string>(type: "text", nullable: true),
                    NoRekening = table.Column<string>(type: "text", nullable: true),
                    NamaPemilik = table.Column<string>(type: "text", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Supplier", x => x.SupplierId);
                    table.ForeignKey(
                        name: "FK_Supplier_Wilayah_WilayahId",
                        column: x => x.WilayahId,
                        principalTable: "Wilayah",
                        principalColumn: "WilayahId");
                });

            migrationBuilder.CreateTable(
                name: "Akun",
                columns: table => new
                {
                    AkunId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    PajakId = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    JenisAkunId = table.Column<string>(type: "text", nullable: false),
                    NomorAkun = table.Column<string>(type: "text", nullable: false),
                    ChildOfAkunId = table.Column<string>(type: "text", nullable: true),
                    MataUang = table.Column<string>(type: "text", nullable: false),
                    NamaBank = table.Column<string>(type: "text", nullable: true),
                    NamaPemilik = table.Column<string>(type: "text", nullable: true),
                    NomorRekening = table.Column<string>(type: "text", nullable: true),
                    IsAkunBank = table.Column<bool>(type: "boolean", nullable: false),
                    IsTopParent = table.Column<bool>(type: "boolean", nullable: false),
                    IsSubParent = table.Column<bool>(type: "boolean", nullable: false),
                    IsForPenjualan = table.Column<bool>(type: "boolean", nullable: false),
                    IsForPembelian = table.Column<bool>(type: "boolean", nullable: false),
                    IsForCashIn = table.Column<bool>(type: "boolean", nullable: false),
                    IsForCashOut = table.Column<bool>(type: "boolean", nullable: false),
                    Saldo = table.Column<decimal>(type: "numeric", nullable: false),
                    CoaId = table.Column<string>(type: "text", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Akun", x => x.AkunId);
                    table.ForeignKey(
                        name: "FK_Akun_Akun_ChildOfAkunId",
                        column: x => x.ChildOfAkunId,
                        principalTable: "Akun",
                        principalColumn: "AkunId");
                    table.ForeignKey(
                        name: "FK_Akun_Coa_CoaId",
                        column: x => x.CoaId,
                        principalTable: "Coa",
                        principalColumn: "CoaId");
                    table.ForeignKey(
                        name: "FK_Akun_JenisAkun_JenisAkunId",
                        column: x => x.JenisAkunId,
                        principalTable: "JenisAkun",
                        principalColumn: "JenisAkunId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Akun_Pajak_PajakId",
                        column: x => x.PajakId,
                        principalTable: "Pajak",
                        principalColumn: "PajakId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Karyawan",
                columns: table => new
                {
                    KaryawanId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    JabatanId = table.Column<string>(type: "text", nullable: false),
                    WilayahId = table.Column<string>(type: "text", nullable: true),
                    Kode = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: true),
                    Alamat = table.Column<string>(type: "text", nullable: false),
                    TanggalLahir = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TanggalJoin = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    NoHp = table.Column<string>(type: "text", nullable: true),
                    NoWa = table.Column<string>(type: "text", nullable: true),
                    Telegram = table.Column<string>(type: "text", nullable: true),
                    TelegramChatId = table.Column<string>(type: "text", nullable: true),
                    NamaBank = table.Column<string>(type: "text", nullable: true),
                    NoRekening = table.Column<string>(type: "text", nullable: true),
                    NamaPemilik = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: true),
                    GudangId = table.Column<string>(type: "text", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Karyawan", x => x.KaryawanId);
                    table.ForeignKey(
                        name: "FK_Karyawan_Gudang_GudangId",
                        column: x => x.GudangId,
                        principalTable: "Gudang",
                        principalColumn: "GudangId");
                    table.ForeignKey(
                        name: "FK_Karyawan_Jabatan_JabatanId",
                        column: x => x.JabatanId,
                        principalTable: "Jabatan",
                        principalColumn: "JabatanId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Karyawan_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_Karyawan_Wilayah_WilayahId",
                        column: x => x.WilayahId,
                        principalTable: "Wilayah",
                        principalColumn: "WilayahId");
                });

            migrationBuilder.CreateTable(
                name: "MappingAkun",
                columns: table => new
                {
                    MappingAkunId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    AkunId = table.Column<string>(type: "text", nullable: false),
                    Kode = table.Column<string>(type: "text", nullable: false),
                    MappingConstant = table.Column<string>(type: "text", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MappingAkun", x => x.MappingAkunId);
                    table.ForeignKey(
                        name: "FK_MappingAkun_Akun_AkunId",
                        column: x => x.AkunId,
                        principalTable: "Akun",
                        principalColumn: "AkunId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SaldoBulananAkun",
                columns: table => new
                {
                    SaldoBulananAkunId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    AkunId = table.Column<string>(type: "text", nullable: false),
                    Tanggal = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Saldo = table.Column<decimal>(type: "numeric", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaldoBulananAkun", x => x.SaldoBulananAkunId);
                    table.ForeignKey(
                        name: "FK_SaldoBulananAkun_Akun_AkunId",
                        column: x => x.AkunId,
                        principalTable: "Akun",
                        principalColumn: "AkunId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MetodePembayaran",
                columns: table => new
                {
                    MetodePembayaranId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    Kode = table.Column<string>(type: "text", nullable: false),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    IsNeedVerifikasi = table.Column<bool>(type: "boolean", nullable: false),
                    KaryawanId = table.Column<string>(type: "text", nullable: true),
                    IsCOD = table.Column<bool>(type: "boolean", nullable: false),
                    IsNeedDP = table.Column<bool>(type: "boolean", nullable: false),
                    MinPersentaseDP = table.Column<decimal>(type: "numeric", nullable: true),
                    MinNominalDP = table.Column<decimal>(type: "numeric", nullable: true),
                    IsTempo = table.Column<bool>(type: "boolean", nullable: false),
                    DayJatuhTempo = table.Column<int>(type: "integer", nullable: true),
                    IsMulaiPengemasanPenjualanSetelahVerifikasi = table.Column<bool>(type: "boolean", nullable: false),
                    IsHarusLunasSebelumMulaiPengemasanPenjualan = table.Column<bool>(type: "boolean", nullable: false),
                    IsNeedBuktiPembayaranPenjualan = table.Column<bool>(type: "boolean", nullable: false),
                    IsNeedBuktiPembayaranPembelian = table.Column<bool>(type: "boolean", nullable: false),
                    IsNeedBuktiPembayaranReturPenjualan = table.Column<bool>(type: "boolean", nullable: false),
                    IsNeedBuktiPembayaranReturPembelian = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MetodePembayaran", x => x.MetodePembayaranId);
                    table.ForeignKey(
                        name: "FK_MetodePembayaran_Karyawan_KaryawanId",
                        column: x => x.KaryawanId,
                        principalTable: "Karyawan",
                        principalColumn: "KaryawanId");
                });

            migrationBuilder.CreateTable(
                name: "Pelanggan",
                columns: table => new
                {
                    PelangganId = table.Column<string>(type: "text", nullable: false),
                    TenantId = table.Column<string>(type: "text", nullable: false),
                    Kode = table.Column<string>(type: "text", nullable: false),
                    KodeRef = table.Column<string>(type: "text", nullable: true),
                    Nama = table.Column<string>(type: "text", nullable: false),
                    GroupPelangganId = table.Column<string>(type: "text", nullable: true),
                    TipePelangganId = table.Column<string>(type: "text", nullable: true),
                    WilayahId = table.Column<string>(type: "text", nullable: true),
                    DetailWilayah = table.Column<string>(type: "text", nullable: true),
                    Alamat = table.Column<string>(type: "text", nullable: false),
                    KaryawanId = table.Column<string>(type: "text", nullable: true),
                    NamaSales = table.Column<string>(type: "text", nullable: true),
                    TanggalJoin = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Telepon = table.Column<string>(type: "text", nullable: true),
                    NoHp = table.Column<string>(type: "text", nullable: true),
                    Telegram = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true),
                    SumberAgen = table.Column<string>(type: "text", nullable: true),
                    NamaTokoOffline = table.Column<string>(type: "text", nullable: true),
                    NamaTokoOnline = table.Column<string>(type: "text", nullable: true),
                    LinkTokoOnline = table.Column<string>(type: "text", nullable: true),
                    Latitude = table.Column<double>(type: "double precision", nullable: true),
                    Longitude = table.Column<double>(type: "double precision", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Deskripsi = table.Column<string>(type: "text", nullable: true),
                    RecordStatus = table.Column<string>(type: "text", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    ModifiedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pelanggan", x => x.PelangganId);
                    table.ForeignKey(
                        name: "FK_Pelanggan_GroupPelanggan_GroupPelangganId",
                        column: x => x.GroupPelangganId,
                        principalTable: "GroupPelanggan",
                        principalColumn: "GroupPelangganId");
                    table.ForeignKey(
                        name: "FK_Pelanggan_Karyawan_KaryawanId",
                        column: x => x.KaryawanId,
                        principalTable: "Karyawan",
                        principalColumn: "KaryawanId");
                    table.ForeignKey(
                        name: "FK_Pelanggan_TipePelanggan_TipePelangganId",
                        column: x => x.TipePelangganId,
                        principalTable: "TipePelanggan",
                        principalColumn: "TipePelangganId");
                    table.ForeignKey(
                        name: "FK_Pelanggan_Wilayah_WilayahId",
                        column: x => x.WilayahId,
                        principalTable: "Wilayah",
                        principalColumn: "WilayahId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Akun_ChildOfAkunId",
                table: "Akun",
                column: "ChildOfAkunId");

            migrationBuilder.CreateIndex(
                name: "IX_Akun_CoaId",
                table: "Akun",
                column: "CoaId");

            migrationBuilder.CreateIndex(
                name: "IX_Akun_JenisAkunId",
                table: "Akun",
                column: "JenisAkunId");

            migrationBuilder.CreateIndex(
                name: "IX_Akun_PajakId",
                table: "Akun",
                column: "PajakId");

            migrationBuilder.CreateIndex(
                name: "IX_Coa_KategoriAkunId",
                table: "Coa",
                column: "KategoriAkunId");

            migrationBuilder.CreateIndex(
                name: "IX_Gudang_WilayahId",
                table: "Gudang",
                column: "WilayahId");

            migrationBuilder.CreateIndex(
                name: "IX_Karyawan_GudangId",
                table: "Karyawan",
                column: "GudangId");

            migrationBuilder.CreateIndex(
                name: "IX_Karyawan_JabatanId",
                table: "Karyawan",
                column: "JabatanId");

            migrationBuilder.CreateIndex(
                name: "IX_Karyawan_UserId",
                table: "Karyawan",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Karyawan_WilayahId",
                table: "Karyawan",
                column: "WilayahId");

            migrationBuilder.CreateIndex(
                name: "IX_MappingAkun_AkunId",
                table: "MappingAkun",
                column: "AkunId");

            migrationBuilder.CreateIndex(
                name: "IX_MetodePembayaran_KaryawanId",
                table: "MetodePembayaran",
                column: "KaryawanId");

            migrationBuilder.CreateIndex(
                name: "IX_Pelanggan_GroupPelangganId",
                table: "Pelanggan",
                column: "GroupPelangganId");

            migrationBuilder.CreateIndex(
                name: "IX_Pelanggan_KaryawanId",
                table: "Pelanggan",
                column: "KaryawanId");

            migrationBuilder.CreateIndex(
                name: "IX_Pelanggan_TipePelangganId",
                table: "Pelanggan",
                column: "TipePelangganId");

            migrationBuilder.CreateIndex(
                name: "IX_Pelanggan_WilayahId",
                table: "Pelanggan",
                column: "WilayahId");

            migrationBuilder.CreateIndex(
                name: "IX_SaldoBulananAkun_AkunId_TenantId_Tanggal",
                table: "SaldoBulananAkun",
                columns: new[] { "AkunId", "TenantId", "Tanggal" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_WilayahId",
                table: "Supplier",
                column: "WilayahId");

            migrationBuilder.CreateIndex(
                name: "IX_TenantConfig_TenantId",
                table: "TenantConfig",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_UserNotifikasi_UserId",
                table: "UserNotifikasi",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRole_RoleId",
                table: "UserRole",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRole_UserId",
                table: "UserRole",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Jenis");

            migrationBuilder.DropTable(
                name: "Kurir");

            migrationBuilder.DropTable(
                name: "MappingAkun");

            migrationBuilder.DropTable(
                name: "Merek");

            migrationBuilder.DropTable(
                name: "MetodePembayaran");

            migrationBuilder.DropTable(
                name: "Pelanggan");

            migrationBuilder.DropTable(
                name: "RoleModul");

            migrationBuilder.DropTable(
                name: "SaldoBulananAkun");

            migrationBuilder.DropTable(
                name: "Satuan");

            migrationBuilder.DropTable(
                name: "Supplier");

            migrationBuilder.DropTable(
                name: "TenantConfig");

            migrationBuilder.DropTable(
                name: "UserNotifikasi");

            migrationBuilder.DropTable(
                name: "UserRole");

            migrationBuilder.DropTable(
                name: "GroupPelanggan");

            migrationBuilder.DropTable(
                name: "Karyawan");

            migrationBuilder.DropTable(
                name: "TipePelanggan");

            migrationBuilder.DropTable(
                name: "Akun");

            migrationBuilder.DropTable(
                name: "Tenant");

            migrationBuilder.DropTable(
                name: "Role");

            migrationBuilder.DropTable(
                name: "Gudang");

            migrationBuilder.DropTable(
                name: "Jabatan");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "Coa");

            migrationBuilder.DropTable(
                name: "JenisAkun");

            migrationBuilder.DropTable(
                name: "Pajak");

            migrationBuilder.DropTable(
                name: "Wilayah");

            migrationBuilder.DropTable(
                name: "KategoriAkun");
        }
    }
}
