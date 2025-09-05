using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Zen.Barcode;

namespace tasarım
{
public partial class Form1 : Form
{
private string connectionString = @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=C:\Users\mm\desktop\KOMUR.accdb;";

public Form1()
{
InitializeComponent();
dataGridView1.CellClick += dataGridView1_CellClick;
}

private void Form1_Load(object sender, EventArgs e)
{
LoadData();
}

private void LoadData()
{
string query = "SELECT * FROM NUMUNEKABUL";

using (OleDbConnection connection = new OleDbConnection(connectionString))
{
try
{
connection.Open();
OleDbDataAdapter dataAdapter = new OleDbDataAdapter(query, connection);
DataTable dataTable = new DataTable();
dataAdapter.Fill(dataTable);
dataGridView1.DataSource = dataTable;
dataGridView1.Columns["BARKOD NO"].DefaultCellStyle.Format = "000000";
}
catch (Exception ex)
{
MessageBox.Show("Veri yüklenirken bir hata oluştu: " + ex.Message);
}
}
}

private void button1_Click(object sender, EventArgs e)
{
if (string.IsNullOrWhiteSpace(firma.Text) ||
string.IsNullOrWhiteSpace(partino.Text) ||
string.IsNullOrWhiteSpace(gkmiktar.Text) ||
string.IsNullOrWhiteSpace(numunealan.Text) ||
string.IsNullOrWhiteSpace(muhurno.Text))
{
MessageBox.Show("Lütfen tüm alanları doldurun.");
return;
}
DateTime startDate = partibaslangic.Value;
DateTime endDate = partibitis.Value;

string query = "INSERT INTO NUMUNEKABUL ([FİRMA], [PARTİ NO], [MİKTAR], [NUMUNEYİ ALAN], [BAŞLANGIÇ TARİHİ], [BİTİŞ TARİHİ], [MÜHÜR NO]) VALUES (?, ?, ?, ?, ?, ?, ?)";

using (OleDbConnection connection = new OleDbConnection(connectionString))
{
try
{
connection.Open();

using (OleDbCommand command = new OleDbCommand(query, connection))
{
command.Parameters.AddWithValue("@FİRMA", firma.Text);
command.Parameters.AddWithValue("@PARTİ NO", partino.Text);
command.Parameters.AddWithValue("@MİKTAR", gkmiktar.Text);
command.Parameters.AddWithValue("@NUMUNEYİ ALAN", numunealan.Text);
command.Parameters.AddWithValue("@BAŞLANGIÇ TARİHİ", startDate.ToString("yyyy-MM-dd"));
command.Parameters.AddWithValue("@BİTİŞ TARİHİ", endDate.ToString("yyyy-MM-dd"));
command.Parameters.AddWithValue("@MÜHÜR NO", muhurno.Text);

command.ExecuteNonQuery();

string getLastBarkodNoQuery = "SELECT MAX([BARKOD NO]) FROM NUMUNEKABUL";
OleDbCommand getLastBarkodNoCommand = new OleDbCommand(getLastBarkodNoQuery, connection);
object result = getLastBarkodNoCommand.ExecuteScalar();
string barkodNo = result != DBNull.Value ? result.ToString() : "Bulunamadı";
barkodNo = barkodNo.PadLeft(6, '0');

MessageBox.Show($"Veri başarıyla eklendi.\nBarkod No: {barkodNo}");

PrintBarcode(barkodNo);
LoadData();
}
}
catch (Exception ex)
{
MessageBox.Show("Veri eklenirken bir hata oluştu: " + ex.Message);
}
}
}

private void PrintBarcode(string barcodeText)
{
int numberOfCopies = (int)numericUpDown1.Value;
int currentCopy = 0;
PrintDocument printDoc = new PrintDocument();

printDoc.PrintPage += (sender, e) =>
{
Image barcodeImage = GenerateBarcodeImage(barcodeText);

float x = 225;
float y = 100;
float imageWidth = barcodeImage.Width;
float imageHeight = barcodeImage.Height;
float textPadding = 0;

e.Graphics.DrawImage(barcodeImage, x, y);
Font font = new Font("Verdana", 35);
SolidBrush brush = new SolidBrush(Color.Black);
float textX = x + 100;
float textY = y + imageHeight + textPadding;
e.Graphics.DrawString(barcodeText, font, brush, textX, textY);

currentCopy++;
if (currentCopy < numberOfCopies)
{
e.HasMorePages = true;
}
else
{
e.HasMorePages = false;
}
};

PrintDialog printDlg = new PrintDialog();
printDlg.Document = printDoc;

if (printDlg.ShowDialog() == DialogResult.OK)
{
printDoc.Print();
}
}

private Image GenerateBarcodeImage(string barcodeText)
{
int barcodeWidth = 500;
int barcodeHeight = 300;

BarcodeDraw barcode = BarcodeDrawFactory.Code128WithChecksum;
Image barcodeImage = barcode.Draw(barcodeText, barcodeWidth);
return ResizeImage(barcodeImage, barcodeWidth, barcodeHeight);
}

private Image ResizeImage(Image image, int width, int height)
{
Bitmap newImage = new Bitmap(width, height);
using (Graphics g = Graphics.FromImage(newImage))
{
g.DrawImage(image, 0, 0, width, height);
}
return newImage;
}

private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
{
if (sender is DataGridView dgv && e.RowIndex >= 0)
{
DataGridViewRow row = dgv.Rows[e.RowIndex];

firma.Text = row.Cells["FİRMA"].Value?.ToString() ?? string.Empty;
partino.Text = row.Cells["PARTİ NO"].Value?.ToString() ?? string.Empty;
gkmiktar.Text = row.Cells["MİKTAR"].Value?.ToString() ?? string.Empty;
numunealan.Text = row.Cells["NUMUNEYİ ALAN"].Value?.ToString() ?? string.Empty;
partibaslangic.Value = row.Cells["BAŞLANGIÇ TARİHİ"].Value != DBNull.Value ? Convert.ToDateTime(row.Cells["BAŞLANGIÇ TARİHİ"].Value) : partibaslangic.Value;
partibitis.Value = row.Cells["BİTİŞ TARİHİ"].Value != DBNull.Value ? Convert.ToDateTime(row.Cells["BİTİŞ TARİHİ"].Value) : partibitis.Value;
muhurno.Text = row.Cells["MÜHÜR NO"].Value?.ToString() ?? string.Empty;
}
}

private void buttonguncelle_Click(object sender, EventArgs e)
{
if (string.IsNullOrWhiteSpace(firma.Text) ||
string.IsNullOrWhiteSpace(partino.Text) ||
string.IsNullOrWhiteSpace(gkmiktar.Text) ||
string.IsNullOrWhiteSpace(numunealan.Text) ||
string.IsNullOrWhiteSpace(muhurno.Text))
{
MessageBox.Show("Lütfen tüm alanları doldurun.");
return;
}
UpdateData();
}

private void UpdateData()
{
if (dataGridView1.SelectedRows.Count > 0)
{
DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
var barkodNoCell = selectedRow.Cells["BARKOD NO"].Value;
string barkodNo = barkodNoCell?.ToString() ?? string.Empty;

string query = "UPDATE NUMUNEKABUL SET [FİRMA] = ?, [PARTİ NO] = ?, [MİKTAR] = ?, [NUMUNEYİ ALAN] = ?, [BAŞLANGIÇ TARİHİ] = ?, [BİTİŞ TARİHİ] = ?, [MÜHÜR NO] = ? WHERE [BARKOD NO] = ?";

using (OleDbConnection connection = new OleDbConnection(connectionString))
{
try
{
connection.Open();

using (OleDbCommand command = new OleDbCommand(query, connection))
{
command.Parameters.AddWithValue("@FİRMA", firma.Text);
command.Parameters.AddWithValue("@PARTİ NO", partino.Text);
command.Parameters.AddWithValue("@MİKTAR", gkmiktar.Text);
command.Parameters.AddWithValue("@NUMUNEYİ ALAN", numunealan.Text);
command.Parameters.AddWithValue("@BAŞLANGIÇ TARİHİ", partibaslangic.Value.ToString("yyyy-MM-dd"));
command.Parameters.AddWithValue("@BİTİŞ TARİHİ", partibitis.Value.ToString("yyyy-MM-dd"));
command.Parameters.AddWithValue("@MÜHÜR NO", muhurno.Text);
command.Parameters.AddWithValue("@BARKOD NO", barkodNo);

command.ExecuteNonQuery();

MessageBox.Show("Veri başarıyla güncellendi.");

LoadData();
}
}
catch (Exception ex)
{
MessageBox.Show("Veri güncellenirken bir hata oluştu: " + ex.Message);
}
}
}
else
{
MessageBox.Show("Güncellemek için bir satır seçin.");
}
}
}
}