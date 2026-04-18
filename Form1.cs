using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ICO_EDITOR
{
    public partial class Form1 : Form
    {
        // フォームのフィールド
        private ImageList smallThumbs;
        private List<Bitmap> fullResImages;

        // 対応拡張子
        private static readonly string[] SupportedImageExtensions = new[]
        {
            ".bmp", ".gif", ".jpeg", ".jpg", ".jpe", ".png"
        };


        public Form1()
        {
            InitializeComponent();

            fullResImages = new List<Bitmap>();

            // SmallImageList 初期化
            smallThumbs = new ImageList();

            smallThumbs.ColorDepth = ColorDepth.Depth32Bit;
            smallThumbs.ImageSize = new Size(64, 64); // サムネサイズ
            listViewImages.SmallImageList = smallThumbs;

            // ListView設定
            listViewImages.View = View.Details;
            listViewImages.Columns.Add("Image", 100);
            listViewImages.Columns.Add("Size", 80);
            listViewImages.Columns.Add("Format", 80);
            listViewImages.Columns.Add("Data Type", 120);

            checkBoxRealSize.Checked = true;

        }

        private void listViewImages_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

                // PNG ファイルのみ許可
                if (files.All(f =>
                {
                    string ext = Path.GetExtension(f);
                    return ext.Equals(".png", StringComparison.OrdinalIgnoreCase) ||
                           ext.Equals(".ico", StringComparison.OrdinalIgnoreCase);
                }))
                {
                    e.Effect = DragDropEffects.Copy;
                }
                else
                {
                    e.Effect = DragDropEffects.None;
                }

            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void listViewImages_DragDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;

            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

            foreach (string file in files)
            {
                LoadImageFile(file);
            }
        }

        private void LoadImageFile(string file)
        {
            string ext = Path.GetExtension(file).ToLowerInvariant();

            if (SupportedImageExtensions.Contains(ext))
            {
                AddImageToList(file);
                return;
            }

            if (ext == ".ico")
            {
                var ans = MessageBox.Show(
                    "ICO を読み込むと現在のリストはすべてクリアされます。\n続行しますか？",
                    "注意", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (ans == DialogResult.No) return;

                listViewImages.Items.Clear();
                smallThumbs.Images.Clear();
                fullResImages.Clear();

                try
                {
                    var entries = ExtractImagesFromIco_AllSupported(file); // List<(Bitmap, DataType)>
                    foreach (var entry in entries)
                    {
                        var bmp = entry.Item1;
                        var dataType = entry.Item2;
                        AddBitmapToList(bmp, $"{bmp.Width}×{bmp.Height}", "ICO", dataType);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString(), "ICO読み込みエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                return;
            }

            // 未対応形式
            string supported = string.Join(" / ", SupportedImageExtensions.Select(s => s.TrimStart('.').ToUpper()));
            MessageBox.Show($"対応している画像形式は {supported} および ICO のみです。",
                            "読み込み不可", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }



        private void AddImageToList(string path)
        {
            try
            {
                using (Image img = Image.FromFile(path))
                {
                    string format = GetFormatName(img);
                    AddBitmapToList(
                        new Bitmap(img),
                        $"{img.Width}×{img.Height}", // Size
                        format,                      // Format
                        format                       // Data Type
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"画像読み込みエラー: {path}\n{ex.Message}");
            }
        }

        private string GetFormatName(Image img)
        {
            if (img.RawFormat.Equals(ImageFormat.Jpeg)) return "JPEG";
            if (img.RawFormat.Equals(ImageFormat.Png)) return "PNG";
            if (img.RawFormat.Equals(ImageFormat.Bmp)) return "BMP";
            if (img.RawFormat.Equals(ImageFormat.Gif)) return "GIF";
            if (img.RawFormat.Equals(ImageFormat.Tiff)) return "TIFF";
            return "Unknown";
        }





        private void AddBitmapToList(Bitmap bmp, string sizeText, string fmt, string dataType)
        {
            // フル解像度を保持（Cloneで独立コピー）
            fullResImages.Add((Bitmap)bmp.Clone());

            // サムネイル作成
            Bitmap thumb = CreateThumbnail(bmp, smallThumbs.ImageSize);
            smallThumbs.Images.Add(thumb);
            int idx = smallThumbs.Images.Count - 1;

            // ListViewItem作成
            var item = new ListViewItem("", idx);
            item.SubItems.Add(sizeText);
            item.SubItems.Add(fmt);
            item.SubItems.Add(dataType);
            listViewImages.Items.Add(item);
        }


        private struct IcoEntry
        {
            public int Width, Height;
            public uint Length, Offset;
        }

        private List<(Bitmap bmp, string dataType)> ExtractImagesFromIco_AllSupported(string path)
        {
            var results = new List<(Bitmap, string)>();

            using (var fs = File.OpenRead(path))
            using (var br = new BinaryReader(fs))
            {
                ushort reserved = br.ReadUInt16();
                ushort type = br.ReadUInt16();
                ushort count = br.ReadUInt16();
                if (reserved != 0 || type != 1)
                    throw new InvalidDataException("ICOヘッダが不正です");

                var entries = new List<IcoEntry>();
                for (int i = 0; i < count; i++)
                {
                    byte w = br.ReadByte();
                    byte h = br.ReadByte();
                    br.ReadByte(); // color count
                    br.ReadByte(); // reserved
                    br.ReadUInt16(); // planes
                    br.ReadUInt16(); // bitcount
                    uint len = br.ReadUInt32();
                    uint offset = br.ReadUInt32();

                    entries.Add(new IcoEntry
                    {
                        Width = (w == 0) ? 256 : w,
                        Height = (h == 0) ? 256 : h,
                        Length = len,
                        Offset = offset
                    });
                }

                for (int i = 0; i < entries.Count; i++)
                {
                    var e = entries[i];
                    fs.Seek(e.Offset, SeekOrigin.Begin);
                    byte[] data = br.ReadBytes((int)e.Length);

                    // PNG 判定
                    bool isPng = data.Length > 8 &&
                                 data[0] == 0x89 && data[1] == 0x50 &&
                                 data[2] == 0x4E && data[3] == 0x47;

                    if (isPng)
                    {
                        using (var ms = new MemoryStream(data))
                            results.Add((new Bitmap(ms), "PNG"));
                        continue;
                    }

                    // DIB 展開
                    Bitmap bmp = DecodeDIB(data, out string typeName);
                    results.Add((bmp, typeName));
                }
            }

            return results;
        }

        private Bitmap DecodeDIB(byte[] data, out string dataType)
        {
            int biSize = BitConverter.ToInt32(data, 0);
            int biWidth = BitConverter.ToInt32(data, 4);
            int biHeight = BitConverter.ToInt32(data, 8) / 2; // 高さ補正
            short biPlanes = BitConverter.ToInt16(data, 12);
            short biBitCount = BitConverter.ToInt16(data, 14);
            int biCompression = BitConverter.ToInt32(data, 16);
            int biSizeImage = BitConverter.ToInt32(data, 20);
            int biClrUsed = BitConverter.ToInt32(data, 32);

            if (biClrUsed == 0 && biBitCount <= 8)
                biClrUsed = 1 << biBitCount;

            // パレット読み込み
            int paletteOffset = biSize;
            var palette = new Color[biClrUsed];
            for (int i = 0; i < biClrUsed; i++)
            {
                byte b = data[paletteOffset + i * 4 + 0];
                byte g = data[paletteOffset + i * 4 + 1];
                byte r = data[paletteOffset + i * 4 + 2];
                palette[i] = Color.FromArgb(r, g, b);
            }

            // ピクセルデータ開始位置
            int pixelOffset = biSize + (biClrUsed * 4);

            byte[] rgba = new byte[biWidth * biHeight * 4]; // BGRA 出力

            // --- カラー部分の展開 ---
            if (biCompression == 0) // BI_RGB (非圧縮)
            {
                DecodeUncompressed(data, pixelOffset, biWidth, biHeight, biBitCount, palette, rgba);
            }
            else if (biCompression == 1) // BI_RLE8
            {
                DecodeRLE8(data, pixelOffset, biWidth, biHeight, palette, rgba);
            }
            else if (biCompression == 2) // BI_RLE4
            {
                DecodeRLE4(data, pixelOffset, biWidth, biHeight, palette, rgba);
            }
            else
            {
                throw new NotSupportedException($"未対応の圧縮形式: {biCompression}");
            }

            // --- マスク適用 ---
            if (biBitCount < 32) // 古典的DIBは1bitマスクを使う
            {
                ApplyMaskToRgba(data, biSize, biClrUsed, biWidth, biHeight, biBitCount, rgba);
            }

            // DataType文字列
            bool hasMask = (biBitCount < 32);
            dataType = hasMask
                ? $"{biBitCount}bpp DIB + Mask"
                : $"{biBitCount}bpp DIB";

            return CreateBitmapFromRGBA(rgba, biWidth, biHeight);
        }

        private void ApplyMaskToRgba(byte[] data, int biSize, int biClrUsed,
                             int width, int height, int bpp, byte[] rgba)
        {
            // パレットがある場合はヘッダ後にパレット領域があるので加算
            int maskOffset = biSize + (biClrUsed * 4);

            // カラー画像データ長（4バイト境界）
            int colorRowSize = ((width * bpp + 31) / 32) * 4;
            maskOffset += colorRowSize * height;

            // マスク領域の1行あたりのバイト数（4バイト境界）
            int maskRowSize = ((width + 31) / 32) * 4;

            // 下から上に1行ずつ処理（ICOのDIBは上下反転）
            for (int y = 0; y < height; y++)
            {
                int maskRow = maskOffset + (maskRowSize * y);

                for (int x = 0; x < width; x++)
                {
                    int byteIndex = maskRow + (x / 8);
                    int bitIndex = 7 - (x % 8);

                    bool transparent = ((data[byteIndex] >> bitIndex) & 1) != 0;

                    if (transparent)
                    {
                        int di = ((height - 1 - y) * width + x) * 4; // RGBAの上下反転
                        rgba[di + 3] = 0; // α=0（透明）
                    }
                }
            }
        }



        private void DecodeUncompressed(byte[] src, int offset, int width, int height,
                                int bpp, Color[] palette, byte[] dest)
        {
            int strideSrc = ((width * bpp + 31) / 32) * 4; // 4バイト境界
            for (int y = 0; y < height; y++)
            {
                int srcRow = offset + (height - 1 - y) * strideSrc;
                for (int x = 0; x < width; x++)
                {
                    Color c;
                    if (bpp == 32)
                    {
                        byte b = src[srcRow + x * 4 + 0];
                        byte g = src[srcRow + x * 4 + 1];
                        byte r = src[srcRow + x * 4 + 2];
                        byte a = src[srcRow + x * 4 + 3];
                        c = Color.FromArgb(a, r, g, b);
                    }
                    else if (bpp == 24)
                    {
                        byte b = src[srcRow + x * 3 + 0];
                        byte g = src[srcRow + x * 3 + 1];
                        byte r = src[srcRow + x * 3 + 2];
                        c = Color.FromArgb(255, r, g, b);
                    }
                    else if (bpp <= 8)
                    {
                        int index;
                        if (bpp == 8)
                            index = src[srcRow + x] & 0xFF;
                        else if (bpp == 4)
                        {
                            int b4 = src[srcRow + x / 2];
                            index = (x % 2 == 0) ? (b4 >> 4) & 0x0F : b4 & 0x0F;
                        }
                        else // 1bpp
                        {
                            int b1 = src[srcRow + x / 8];
                            index = (b1 >> (7 - (x % 8))) & 0x01;
                        }
                        c = palette[index];
                    }
                    else
                    {
                        throw new NotSupportedException($"未対応のbpp: {bpp}");
                    }

                    int di = (y * width + x) * 4;
                    dest[di + 0] = c.B;
                    dest[di + 1] = c.G;
                    dest[di + 2] = c.R;
                    dest[di + 3] = c.A;
                }
            }
        }


        private void DecodeRLE8(byte[] src, int offset, int width, int height,
                        Color[] palette, byte[] dest)
        {
            int x = 0, y = height - 1;
            int p = offset;

            while (p < src.Length && y >= 0)
            {
                byte count = src[p++];
                byte val = src[p++];

                if (count > 0) // run length
                {
                    for (int i = 0; i < count; i++)
                    {
                        Color c = palette[val];
                        int di = (y * width + x) * 4;
                        dest[di + 0] = c.B;
                        dest[di + 1] = c.G;
                        dest[di + 2] = c.R;
                        dest[di + 3] = 255;
                        x++;
                    }
                }
                else
                {
                    if (val == 0) // EOL
                    {
                        x = 0;
                        y--;
                    }
                    else if (val == 1) // EOB
                    {
                        break;
                    }
                    else if (val == 2) // delta
                    {
                        byte dx = src[p++];
                        byte dy = src[p++];
                        x += dx;
                        y -= dy;
                    }
                    else // absolute
                    {
                        for (int i = 0; i < val; i++)
                        {
                            byte idx = src[p++];
                            Color c = palette[idx];
                            int di = (y * width + x) * 4;
                            dest[di + 0] = c.B;
                            dest[di + 1] = c.G;
                            dest[di + 2] = c.R;
                            dest[di + 3] = 255;
                            x++;
                        }
                        if ((val & 1) == 1) p++; // padding
                    }
                }
            }
        }

        private void DecodeRLE4(byte[] src, int offset, int width, int height,
                        Color[] palette, byte[] dest)
        {
            int x = 0, y = height - 1;
            int p = offset;

            while (p < src.Length && y >= 0)
            {
                byte count = src[p++];
                byte val = src[p++];

                if (count > 0) // run length
                {
                    int hi = (val >> 4) & 0x0F;
                    int lo = val & 0x0F;
                    for (int i = 0; i < count; i++)
                    {
                        int idx = (i % 2 == 0) ? hi : lo;
                        Color c = palette[idx];
                        int di = (y * width + x) * 4;
                        dest[di + 0] = c.B;
                        dest[di + 1] = c.G;
                        dest[di + 2] = c.R;
                        dest[di + 3] = 255;
                        x++;
                    }
                }
                else
                {
                    if (val == 0) // EOL
                    {
                        x = 0;
                        y--;
                    }
                    else if (val == 1) // EOB
                    {
                        break;
                    }
                    else if (val == 2) // delta
                    {
                        byte dx = src[p++];
                        byte dy = src[p++];
                        x += dx;
                        y -= dy;
                    }
                    else // absolute
                    {
                        int n = val;
                        int bytesToRead = ((n + 1) / 2);
                        for (int i = 0; i < bytesToRead; i++)
                        {
                            byte b = src[p++];
                            int hi = (b >> 4) & 0x0F;
                            int lo = b & 0x0F;
                            for (int nib = 0; nib < 2 && (i * 2 + nib) < n; nib++)
                            {
                                int idx = (nib == 0) ? hi : lo;
                                Color c = palette[idx];
                                int di = (y * width + x) * 4;
                                dest[di + 0] = c.B;
                                dest[di + 1] = c.G;
                                dest[di + 2] = c.R;
                                dest[di + 3] = 255;
                                x++;
                            }
                        }
                        if (((n + 1) / 2) % 2 == 1) p++; // padding
                    }
                }
            }
        }


        private Bitmap CreateBitmapFromRGBA(byte[] rgba, int width, int height)
        {
            var bmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            var bmpData = bmp.LockBits(new Rectangle(0, 0, width, height),
                                       ImageLockMode.WriteOnly, bmp.PixelFormat);
            Marshal.Copy(rgba, 0, bmpData.Scan0, rgba.Length);
            bmp.UnlockBits(bmpData);
            return bmp;
        }


        private Bitmap CreateThumbnail(Image original, Size targetSize)
        {
            // 比率を維持して縮小
            float ratioX = (float)targetSize.Width / original.Width;
            float ratioY = (float)targetSize.Height / original.Height;
            float ratio = Math.Min(ratioX, ratioY); // 小さい方の比率を採用

            int newWidth = (int)(original.Width * ratio);
            int newHeight = (int)(original.Height * ratio);

            // サムネ用Bitmapを作成
            Bitmap thumb = new Bitmap(targetSize.Width, targetSize.Height);
            using (Graphics g = Graphics.FromImage(thumb))
            {
                g.Clear(Color.Transparent); // 背景透明
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                // 中央に描画
                int offsetX = (targetSize.Width - newWidth) / 2;
                int offsetY = (targetSize.Height - newHeight) / 2;
                g.DrawImage(original, offsetX, offsetY, newWidth, newHeight);
            }
            return thumb;
        }


        private void DeleteSelectedItems()
        {
            if (listViewImages.SelectedItems.Count == 0)
                return;

            // 選択されたアイテムのリストをコピー
            var selectedItems = listViewImages.SelectedItems.Cast<ListViewItem>().ToList();

            // ImageIndexの降順でソート（後ろから消す）
            var sorted = selectedItems
                .Where(item => item.ImageIndex >= 0)
                .OrderByDescending(item => item.ImageIndex)
                .ToList();

            foreach (var item in sorted)
            {
                int imgIndex = item.ImageIndex;

                // ListViewから削除
                listViewImages.Items.Remove(item);

                // ImageList と fullResImages から削除
                if (imgIndex < smallThumbs.Images.Count)
                {
                    smallThumbs.Images.RemoveAt(imgIndex);
                    fullResImages.RemoveAt(imgIndex);
                }
            }

            // インデックス再設定（順序正しく）
            for (int i = 0; i < listViewImages.Items.Count; i++)
            {
                listViewImages.Items[i].ImageIndex = i;
            }
        }


        private void UpdatePreviewImage()
        {
            if (listViewImages.SelectedIndices.Count == 0)
            {
                pictureBoxPreview.Image = null;
                return;
            }

            int idx = listViewImages.SelectedIndices[0];

            if (idx >= 0 && idx < fullResImages.Count)
            {
                Bitmap img = (Bitmap)fullResImages[idx].Clone();
                pictureBoxPreview.Image = img;

                if (checkBoxRealSize.Checked)
                {
                    // 等倍表示
                    pictureBoxPreview.Dock = DockStyle.None;
                    pictureBoxPreview.SizeMode = PictureBoxSizeMode.Normal;
                    pictureBoxPreview.Size = img.Size;
                }
                else
                {
                    // 親にフィット
                    pictureBoxPreview.Dock = DockStyle.Fill;
                    pictureBoxPreview.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }


        private void listViewImages_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePreviewImage();
        }


        private void checkBoxRealSize_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePreviewImage();
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InfoForm.ShowSingleton();
        }

        private void saveIcoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveIcoFile();
        }

        private void listViewImages_KeyDown(object sender, KeyEventArgs e)
        {
            // Ctrl + A で全選択
            if (e.Control && e.KeyCode == Keys.A)
            {
                foreach (ListViewItem item in listViewImages.Items)
                {
                    item.Selected = true;
                }
                e.Handled = true;
                return;
            }

            // Deleteキーで削除
            if (e.KeyCode == Keys.Delete)
            {
                DeleteSelectedItems();
            }
        }

        private void SaveIcoFile()
        {
            // ① 画像リストが空なら警告して終了
            if (fullResImages == null || fullResImages.Count == 0)
            {
                MessageBox.Show("保存する画像がありません。\nまず 1 枚以上の画像をリストに追加してください。",
                                "保存できません", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ② 通常の保存ダイアログ
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "ICO files (*.ico)|*.ico";
                sfd.Title = "アイコンファイルの保存先を指定してください";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write, FileShare.None))
                        {
                            WriteIcoFile(fs, fullResImages);
                        }
                    }
                    catch (IOException ex)
                    {
                        MessageBox.Show(
                            $"ファイルを開けませんでした。\n他のアプリケーションで使用中の可能性があります。\n\n{ex.Message}",
                            "保存エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                    catch (UnauthorizedAccessException ex)
                    {
                        MessageBox.Show(
                            $"ファイルへのアクセスが拒否されました。\n書き込み権限があるか確認してください。\n\n{ex.Message}",
                            "保存エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                    // 必要なら他の例外（例：SecurityException）もここに追加可能
                }
            }
        }



        private void WriteIcoFile(Stream output, List<Bitmap> images)
        {
            BinaryWriter writer = new BinaryWriter(output);

            // ICONDIR
            writer.Write((ushort)0);  // Reserved
            writer.Write((ushort)1);  // Type: 1 = icon
            writer.Write((ushort)images.Count); // Count

            long dataOffset = 6 + 16 * images.Count;

            List<byte[]> imageDataList = new List<byte[]>();

            foreach (Bitmap bmp in images)
            {
                bool usePng = bmp.Width * bmp.Height >= 16000;

                int width = bmp.Width >= 256 ? 0 : bmp.Width;
                int height = bmp.Height >= 256 ? 0 : bmp.Height;

                byte[] imageData;

                if (usePng)
                {
                    // PNG形式で保存（Windowsが理解できる）
                    using (MemoryStream ms = new MemoryStream())
                    {
                        bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        imageData = ms.ToArray();
                    }
                }
                else
                {
                    // BMP（DIB形式）
                    imageData = ConvertToDIB(bmp);
                }

                imageDataList.Add(imageData);

                // ICONDIRENTRY
                writer.Write((byte)width);         // Width (0 = 256)
                writer.Write((byte)height);        // Height (0 = 256)
                writer.Write((byte)0);             // ColorCount
                writer.Write((byte)0);             // Reserved
                writer.Write((ushort)1);           // Planes
                writer.Write((ushort)32);          // BitCount
                writer.Write(imageData.Length);    // BytesInRes
                writer.Write((uint)dataOffset);    // ImageOffset

                dataOffset += imageData.Length;
            }


            // Write image data
            foreach (byte[] data in imageDataList)
            {
                writer.Write(data);
            }
        }

        private byte[] ConvertToDIB(Bitmap bitmap)
        {
            int width = bitmap.Width;
            int height = bitmap.Height;

            using (MemoryStream ms = new MemoryStream())
            using (BinaryWriter writer = new BinaryWriter(ms))
            {
                // BITMAPINFOHEADER (40 bytes)
                writer.Write(40);                       // biSize
                writer.Write(width);                    // biWidth
                writer.Write(height * 2);               // biHeight (XOR + AND)
                writer.Write((ushort)1);                // biPlanes
                writer.Write((ushort)32);               // biBitCount
                writer.Write(0);                        // biCompression (BI_RGB)
                writer.Write(width * height * 4);       // biSizeImage
                writer.Write(0);                        // biXPelsPerMeter
                writer.Write(0);                        // biYPelsPerMeter
                writer.Write(0);                        // biClrUsed
                writer.Write(0);                        // biClrImportant

                // XOR bitmap data (bottom-up)
                for (int y = height - 1; y >= 0; y--)
                {
                    for (int x = 0; x < width; x++)
                    {
                        Color c = bitmap.GetPixel(x, y);
                        writer.Write(c.B);
                        writer.Write(c.G);
                        writer.Write(c.R);
                        writer.Write(c.A);
                    }
                }

                // AND mask (1-bit-per-pixel, padded to 32-bit boundary per row)
                //αチャンネルが存在するので使用されないが、データ形式上マスクを付加。不透明。
                int maskStride = ((width + 31) / 32) * 4;
                byte[] andMask = new byte[maskStride * height];
                writer.Write(andMask);

                return ms.ToArray();
            }
        }

        private void buttonCreateIco_Click(object sender, EventArgs e)
        {
            SaveIcoFile();
        }

        private void openIcoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "ICO files (*.ico)|*.ico";
                ofd.Title = "ICOファイルを選択してください";
                ofd.Multiselect = false;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    LoadImageFile(ofd.FileName);
                }
            }
        }


        private void openPngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                // 対応拡張子を連結して *.png;*.jpg;*.bmp のような形式に
                string extensions = string.Join(";", SupportedImageExtensions.Select(ext => "*" + ext));
                string description = string.Join(", ", SupportedImageExtensions.Select(ext => ext.TrimStart('.').ToUpper()));

                ofd.Filter = $"対応画像ファイル ({extensions})|{extensions}";
                ofd.Title = "画像ファイルを選択してください";
                ofd.Multiselect = true;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    foreach (string file in ofd.FileNames)
                    {
                        LoadImageFile(file);
                    }
                }
            }
        }


        private void listViewImages_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                // クリック位置のアイテムを取得
                ListViewItem clickedItem = listViewImages.GetItemAt(e.X, e.Y);

                if (clickedItem != null)
                {
                    // クリックされたアイテムがまだ選択されていなければ、それだけを選択状態に
                    if (!clickedItem.Selected)
                    {
                        listViewImages.SelectedItems.Clear();
                        clickedItem.Selected = true;
                    }

                    // コンテキストメニューを表示
                    contextMenuStripListView.Show(listViewImages, e.Location);
                }
                else
                {
                    // 空白を右クリック → メニューは表示しない
                    // 何もしない
                }
            }
        }

        private void DeleteImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteSelectedItems();
        }

        private void SaveAsPngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listViewImages.SelectedItems.Count == 0)
            {
                MessageBox.Show("PNGとして保存する画像が選択されていません。",
                                "保存できません", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string folderPath = SelectFolderWithSaveFileDialog();
            if (string.IsNullOrEmpty(folderPath)) return;

            int savedCount = 0;

            foreach (ListViewItem item in listViewImages.SelectedItems)
            {
                int imgIndex = item.ImageIndex;

                if (imgIndex >= 0 && imgIndex < fullResImages.Count)
                {
                    try
                    {
                        Bitmap bmp = fullResImages[imgIndex];
                        string resolution = $"{bmp.Width}x{bmp.Height}";
                        string filename = Path.Combine(folderPath, $"image_{resolution}_{savedCount}.png");

                        bmp.Save(filename, System.Drawing.Imaging.ImageFormat.Png);
                        savedCount++;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"画像の保存中にエラーが発生しました：\n{ex.Message}",
                                        "保存エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }

            MessageBox.Show($"{savedCount} 件の画像を PNG として保存しました。",
                            "保存完了", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private string SelectFolderWithSaveFileDialog()
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "保存先フォルダを選択してください";
                sfd.Filter = "フォルダを選択してください|*.folder";
                sfd.FileName = "ここに保存"; // 表示名だけ。実際にこのファイルは作らない
                sfd.CheckFileExists = false;
                sfd.CheckPathExists = true;
                sfd.OverwritePrompt = false;
                sfd.ValidateNames = false;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    return Path.GetDirectoryName(sfd.FileName);
                }
                else
                {
                    return null;
                }
            }
        }
    }
}
