using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
namespace App_1Phase
{
    public partial class frmCompareCSV : Form
    {
        bool isnotEqual = false;
        int isFocose = 0;
        int GetCompareFileType = 0;
        enum FileTypeValue { CSV, TOU, CFG, CFH };
        string  openFileDialog_Filter = "Configuration Files (*.csv)|*.CSV";
        string  openFileDialog_Title = "Select Configuration File";
        public frmCompareCSV(int CompareFileType)
        {
            InitializeComponent();
            GetCompareFileType = CompareFileType;
            if (GetCompareFileType == (int)FileTypeValue.CSV)
            {
                openFileDialog_Filter = "Configuration Files (*.csv)|*.CSV";
                openFileDialog_Title = "Select Configuration File";
                this.Text = "Compare Two *.CSV File";
            }
            else if (GetCompareFileType == (int)FileTypeValue.TOU)
            {
                openFileDialog_Filter = "Configuration Files (*.tou)|*.TOU";
                openFileDialog_Title = "Select TOU Configuration File";
                this.Text = "Compare Two *.TOU File";
            }
            else if (GetCompareFileType == (int)FileTypeValue.CFG)
            {
                openFileDialog_Filter = "Configuration Files (*.cfg)|*.CFG";
                openFileDialog_Title = "Select Configuration File";
                this.Text = "Compare Two *.CFG File";
            }
            else if (GetCompareFileType == (int)FileTypeValue.CFH)
            {
                openFileDialog_Filter = "Configuration Files (*.cfh)|*.CFH";
                openFileDialog_Title = "Select Configuration File";
                this.Text = "Compare Two *.CFH File";
            }
            else
            {
                openFileDialog_Filter = "Configuration Files (*.*)|*.*";
                openFileDialog_Title = "Select File";
                this.Text = "Compare Two *.* File";
            }

        }

        private void frmCompareCSV_Load(object sender, EventArgs e)
        {
            lst1stFile.DrawMode = DrawMode.OwnerDrawVariable;
            lst2ndFile.DrawMode = DrawMode.OwnerDrawVariable;
            lst1stFile.DrawItem += new DrawItemEventHandler(lst1stFile_DrawItem);
            lst2ndFile.DrawItem += new DrawItemEventHandler(lst2ndFile_DrawItem);
        }

        private void btnbrowse1stFile_Click(object sender, EventArgs e)
        {
           if(!GetFilePath())return;
           btnCompare_Click(this,e);
        }

        private bool GetFilePath()
        {
            try
            {
              
            openFileDialog1.Multiselect = true;
            openFileDialog1.Filter = openFileDialog_Filter;
            openFileDialog1.Title = openFileDialog_Title;
            openFileDialog1.FileName = "";
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return false;
            string[] fileName = openFileDialog1.FileNames;
            if (fileName.Length >= 1)
            {
              
                if (!File.Exists(fileName[0]))
                {
                    MessageBox.Show("Invalid File Selected, File Not Exist!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                if (fileName.Length <= 1)
                {
                    if (isFocose == 0) txt1stFile.Text = fileName[0];
                    else txt2ndFile.Text = fileName[0];
                }
                else txt1stFile.Text = fileName[0];
            }
            if (fileName.Length >= 2)
            {

                if (!File.Exists(fileName[1]))
                {
                    MessageBox.Show("Invalid File Selected, File Not Exist!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                txt2ndFile.Text = fileName[1];
            }
            return true;
            
             }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Open Selected Configuration File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
 
        private void btnCompare_Click(object sender, EventArgs e)
        {
            try
            {
                lst1stFile.Items.Clear();
                lst2ndFile.Items.Clear();
                isnotEqual = false;
                  
              
                if (!File.Exists(txt1stFile.Text) || !File.Exists(txt2ndFile.Text))
                {
                    MessageBox.Show("Please Select 2 Valid File For Comparision, File Not Exist!", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return ;
                }
                
                string[] Lines1 = File.ReadAllLines(txt1stFile.Text);
                string[] Lines2 = File.ReadAllLines(txt2ndFile.Text);

                if (Lines1.Length > 0 && Lines2.Length > 0)
                {
                    if (Lines1[0].IndexOf("E450") >= 0 && Lines2[0].IndexOf("E450") < 0)
                    {
                        MessageBox.Show("Two Diffrent Meter Type File Selected, Please Compare Same Meter Type (1Phase or 3Phase) File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        
                    }
                    if (Lines1[0].IndexOf("E350") >= 0 && Lines2[0].IndexOf("E350") < 0)
                    {
                        MessageBox.Show("Two Diffrent Meter Type File Selected, Please Compare Same Meter Type (1Phase or 3Phase) File", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        
                    }
                }

                lst1stFile.Items.Add("");
                lst2ndFile.Items.Add("");
                int maxitemLen = Lines1.Length;
                int minitemLen = Lines1.Length;
                if (Lines2.Length > maxitemLen) maxitemLen = Lines2.Length;
                if (Lines2.Length < minitemLen) minitemLen = Lines2.Length;
                for (int line = 0; line < maxitemLen; line++)
                {

                    if (line < minitemLen)
                    {
                        if (Lines1[line].Equals(Lines2[line]))
                        {
                            isnotEqual = false;
                            lst1stFile.Items.Add(Lines1[line]);
                            lst2ndFile.Items.Add(Lines2[line]);
                        }
                        else
                        {
                            isnotEqual = true;
                            lst1stFile.Items.Add("-->" + Lines1[line]);
                            lst2ndFile.Items.Add("-->" + Lines2[line]);

                        }
                    }
                    else
                    {
                        if (Lines1.Length > line) lst1stFile.Items.Add("-->" + Lines1[line]);
                        if (Lines2.Length > line) lst2ndFile.Items.Add("-->" + Lines2[line]);
                    }
                     
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable To Compare Selected File !" + "\n" + ex.Message, "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        }

        private void lst1stFile_DrawItem(object sender, DrawItemEventArgs e)
        {
            try
            {
            e.DrawBackground();
            Brush textBrush = SystemBrushes.ControlText;
            Font drawFont = e.Font;

            if (e.Index > 0)
            {
                if (lst1stFile.Items[e.Index].ToString().IndexOf("-->")>=0) textBrush = Brushes.Red;
                else textBrush = Brushes.Black; 
                e.Graphics.DrawString(lst1stFile.Items[e.Index].ToString(), drawFont, textBrush, e.Bounds);
                
            }
            }
            catch (Exception)
            {
            }
             
        }

        private void lst2ndFile_DrawItem(object sender, DrawItemEventArgs e)
        {
            try
            {
                e.DrawBackground();
                Brush textBrush = SystemBrushes.ControlText;
                Font drawFont = e.Font;

                if (e.Index > 0)
                {
                    if (lst2ndFile.Items[e.Index].ToString().IndexOf("-->") >= 0) textBrush = Brushes.Red;
                    else textBrush = Brushes.Black;
                    e.Graphics.DrawString(lst2ndFile.Items[e.Index].ToString(), drawFont, textBrush, e.Bounds);
                }
            }
            catch (Exception)
            {
            }
             
        }

        private void lst1stFile_DoubleClick(object sender, EventArgs e)
        {
             
                ShowSelectedItemInCompareControl(lst1stFile);
             
        }

        private void lst2ndFile_DoubleClick(object sender, EventArgs e)
        {
             
                ShowSelectedItemInCompareControl(lst2ndFile);
             
        }

        private void lst1stFile_Click(object sender, EventArgs e)
        {
            ShowSelectedItemInCompareControl(lst1stFile);
        }
        
        private void lst2ndFile_Click(object sender, EventArgs e)
        {
            ShowSelectedItemInCompareControl(lst2ndFile);
        }

        private void ShowSelectedItemInCompareControl(ListBox lst)
        {
            try
            {
                lstSelected.Items.Clear();
                if (lst.SelectedIndex < lst1stFile.Items.Count)
                {
                    if (lst1stFile.Items[lst.SelectedIndex].ToString().IndexOf("-->") < 0) lstSelected.Items.Add("1ST File -->" + lst1stFile.Items[lst.SelectedIndex].ToString());
                    else lstSelected.Items.Add("1ST File " + lst1stFile.Items[lst.SelectedIndex].ToString());
                }
                else lstSelected.Items.Add("1ST File -->");
                if (lst.SelectedIndex < lst2ndFile.Items.Count)
                {
                  if (lst2ndFile.Items[lst.SelectedIndex].ToString().IndexOf("-->") < 0) lstSelected.Items.Add("2ND File -->" + lst2ndFile.Items[lst.SelectedIndex].ToString());
                  else lstSelected.Items.Add("2ND File " + lst2ndFile.Items[lst.SelectedIndex].ToString());
                }
                else lstSelected.Items.Add("2ND File -->");
            }
            catch (Exception)
            {

            }
        }

        private void txt1stFile_Click(object sender, EventArgs e)
        {
            isFocose = 0;
        }

        private void txt2ndFile_Click(object sender, EventArgs e)
        {
            isFocose = 1;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
