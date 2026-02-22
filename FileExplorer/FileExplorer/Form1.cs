using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;

namespace VSP__2429_7
{
    public partial class Form1 : Form
    {
        private StringCollection folderCol;
        public Form1()
        {
            InitializeComponent();
            folderCol = new StringCollection();
            CreateHeadersAndFillListView();
            listViewFilesAndFolders.SmallImageList = imageListSmall;
            listViewFilesAndFolders.LargeImageList = imageListLarge;
            PaintListView(@"C:\");
            folderCol.Add(@"C:\");
            
        }
        private void PaintListView(string root)
        {
            try
            {
                ListViewItem lvi;
                ListViewItem.ListViewSubItem lvsi;
                if (root.CompareTo("") == 0) return;
                DirectoryInfo dir = new DirectoryInfo(root);
                DirectoryInfo[] dirs = dir.GetDirectories();
                FileInfo[] files = dir.GetFiles();
                this.listViewFilesAndFolders.Items.Clear();
                this.labCurrPath.Text = root;
                this.listViewFilesAndFolders.BeginUpdate();
                foreach (DirectoryInfo di in dirs)
                {
                    {
                        lvi = new ListViewItem();
                        lvi.Text = di.Name;
                        lvi.ImageIndex = 1;
                        lvi.Tag = di.FullName;
                        lvsi = new ListViewItem.ListViewSubItem();
                        lvsi.Text = di.LastAccessTime.ToString();
                        lvi.SubItems.Add(lvsi);
                        this.listViewFilesAndFolders.Items.Add(lvi);
                    }
                }
                foreach (FileInfo fi in files)
                {
                    lvi = new ListViewItem();
                    lvi.Text = fi.Name;
                    lvi.ImageIndex = 0;
                    lvi.Tag = fi.FullName;
                    lvsi = new ListViewItem.ListViewSubItem();
                    lvsi.Text = fi.Length.ToString();
                    lvi.SubItems.Add(lvsi);
                    lvsi = new ListViewItem.ListViewSubItem();
                    lvsi.Text = fi.LastAccessTime.ToString();
                    lvi.SubItems.Add(lvsi);
                    this.listViewFilesAndFolders.Items.Add(lvi);
                }
                this.listViewFilesAndFolders.EndUpdate();
            }
            catch (SystemException err)
            {
                MessageBox.Show(err.Message);
            }

        }
        private void CreateHeadersAndFillListView()
        {
            ColumnHeader colHead;
            colHead = new ColumnHeader();
            colHead.Text = "Папки/Файлове";
            colHead.Width = 200;
            listViewFilesAndFolders.Columns.Add(colHead);
            colHead = new ColumnHeader();
            colHead.Text = "Размер";
            colHead.Width = 100;
            listViewFilesAndFolders.Columns.Add(colHead);
            colHead = new ColumnHeader();
            colHead.Text = "Последна модификация";
            colHead.Width = 200;
            listViewFilesAndFolders.Columns.Add(colHead);

        }

        private void listViewFilesAndFolders_ItemActivate(object sender, EventArgs e)
        {
            ListView lw = (ListView)sender;
            string filename = lw.SelectedItems[0].Tag.ToString();
            if (lw.SelectedItems[0].ImageIndex == 1)
            {
                PaintListView(filename);
                folderCol.Add(filename);
                

            }
            else
            {
                try
                {
                    System.Diagnostics.Process.Start(filename);

                }
                catch
                {
                    return;
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (folderCol.Count > 1)
            {
                PaintListView(folderCol[folderCol.Count - 2].ToString());
                folderCol.RemoveAt(folderCol.Count - 1);
            }
            else
            {
                PaintListView(folderCol[0].ToString());
            }
        }

        private void radioBtnLargeIcon_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = (RadioButton)sender;
            if (rdb.Checked)
            {
                this.listViewFilesAndFolders.View = View.LargeIcon;
            }
        }

        private void radioBtnSmallIcon_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = (RadioButton)sender;
            if (rdb.Checked)
            {
                this.listViewFilesAndFolders.View = View.SmallIcon;
            }
        }

        private void radioBtnList_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = (RadioButton)sender;
            if (rdb.Checked)
            {
                this.listViewFilesAndFolders.View = View.List;
            }
        }

        private void radioBtnDetails_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = (RadioButton)sender;
            if (rdb.Checked)
            {
                this.listViewFilesAndFolders.View = View.Details;
            }
        }

        private void radioBtnTile_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = (RadioButton)sender;
            if (rdb.Checked)
            {
                listViewFilesAndFolders.View = View.Tile;
            }
        }

     
    }
}
