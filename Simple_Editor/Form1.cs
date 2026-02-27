using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Simple_Editor
{
    public partial class frmMain : Form
       
    {
        private string m_sfileName = "";
        public frmMain()
        {
            InitializeComponent();
            rtfMain.WordWrap = false; // turn word wrap off 
            mnuEditWordWrap.Checked = false; 
        }

        private void clearFormText()
        {
            this.Text = "Simple Editor - [unnamed]";
        }

        private void setFormText(string sFile)
        {
            // create an instance of a FileInfo class and use 
            // it to get the file's name without its path 
            System.IO.FileInfo fInfo;
            fInfo = new System.IO.FileInfo(sFile);
            this.Text = "Simple Editor - [" + fInfo.Name + "]";
        } 
        private void frmMain_Load(object sender, EventArgs e)
        {
            rtfMain.Size = this.ClientSize; 
        }

        private void mnuFileExit_Click(object sender, EventArgs e)
        {
            // exit the application but query user if the text in the box has changed 
            if (rtfMain.Modified == true)
            {
                if (MessageBox.Show("Text has changed - really exit?", "Confirm exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Application.Exit();
                }
            }
            else
            {
                Application.Exit();
            }
        }

        private void mnuFileNew_Click(object sender, EventArgs e)
        {
            // exit the application but query user if the text in the box has changed 
            if (rtfMain.Modified == true)
            {
                if (MessageBox.Show("Text has changed - really exit?", "Confirm exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                     rtfMain.Clear();
                }
            }
            else
            {
                 rtfMain.Clear();
            }
        }

    

        

        private void mnuFileOpen_Click(object sender, EventArgs e)
        {
            bool bDoOpen = true;
            // show an Open File dialog and open the file, but 
            // check that the current text has not changed first 
            if (rtfMain.Modified == true)
            {
                if (MessageBox.Show("Text has changed - really open another document?",
                "Confirm file open", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.No)
                    bDoOpen = false;
            }
            if (bDoOpen == true)
            {
                // get a file to open and open it 
                dlgOpen.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                dlgOpen.FilterIndex = 1;
                if (dlgOpen.ShowDialog() == DialogResult.OK && dlgOpen.FileName.Length > 0)
                {
                    rtfMain.LoadFile(dlgOpen.FileName, RichTextBoxStreamType.PlainText);
                    rtfMain.Modified = false;
                    m_sfileName = dlgOpen.FileName;
                    setFormText(m_sfileName);
                }
            } 

        }

        private void mnuFileSave_Click(object sender, EventArgs e)
        {
            // save the file if we have a filename for it 
            if (m_sfileName != "")
                rtfMain.SaveFile(m_sfileName, RichTextBoxStreamType.PlainText);
            else
                mnuFileSaveAs_Click(sender, e);
        }

        private void mnuFileSaveAs_Click(object sender, EventArgs e)
        {
            // if we have a filename, use that in the dialog, otherwise use 
            // a generic name 
            if (m_sfileName != "")
                dlgSave.FileName = m_sfileName;
            else
                dlgSave.FileName = "SimpleEd1";
            dlgSave.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            dlgSave.FilterIndex = 1;
            dlgSave.DefaultExt = "txt";
            if (dlgSave.ShowDialog() == DialogResult.OK && dlgSave.FileName.Length > 0)
            {
                rtfMain.SaveFile(dlgSave.FileName,
                RichTextBoxStreamType.PlainText);
                rtfMain.Modified = false;
                m_sfileName = dlgSave.FileName;
                setFormText(m_sfileName);
            }
        }


        private void mnuEditWordWrap_Click(object sender, EventArgs e)
        {
            // turn word wrap on and off 
            if (rtfMain.WordWrap == true)
            {
                rtfMain.WordWrap = false;
                mnuEditWordWrap.Checked = false;
            }
            else
            {
                rtfMain.WordWrap = true;
                mnuEditWordWrap.Checked = true;
            }
        }

        private void mnuEditSelectAll_Click(object sender, EventArgs e)
        {
            rtfMain.SelectAll();
        }

        private void delToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you really want to delete all the text?",
"Confirm text deletion", MessageBoxButtons.OKCancel,
MessageBoxIcon.Question) == DialogResult.OK)
                rtfMain.Clear();
        }

        private void mnuEditCut_Click(object sender, EventArgs e)
        {
            // cut the selected text (if any) to the clipboard 
            rtfMain.Cut();
        }

        private void munEditCopy_Click(object sender, EventArgs e)
        {
            rtfMain.Copy();
        }

        private void mnuEditPaste_Click(object sender, EventArgs e)
        {
            rtfMain.Paste(); 
        }

        private void selectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // disable the Cut and Copy menu items if no text is selected 
            if (rtfMain.SelectionLength == 0)
            {
                mnuEditCut.Enabled = false;
                mnuEditCopy.Enabled = false;
            }
            else
            {
                mnuEditCut.Enabled = true;
                mnuEditCopy.Enabled = true;
            }
            // now check to see if we can paste anything 
            IDataObject iData = Clipboard.GetDataObject();
            if (iData.GetDataPresent(DataFormats.Text) == true)
                mnuEditPaste.Enabled = true;
            else
                mnuEditPaste.Enabled = false;
        }
        private void frmMain_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // closing this form will exit the application so we should 
            // query user if the text in the box has changed 
            if (rtfMain.Modified == true)
            {
                if (MessageBox.Show("Text has changed - really exit?", "Confirm exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    e.Cancel = true;
            }
        }

        private void mnuFormatFont_Click(object sender, EventArgs e)
        {
            // set the font dialog to the one we currently use 
            dlgFont.Font = rtfMain.Font;
            if (dlgFont.ShowDialog() == DialogResult.OK)
                rtfMain.Font = dlgFont.Font;
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            // closing this form will exit the application so we should 
            // query user if the text in the box has changed 
            if (rtfMain.Modified == true)
            {
                if (MessageBox.Show("Text has changed - really exit?", "Confirm exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    e.Cancel = true;
            }
        }

        private void mnuHelpAbout_Click(object sender, EventArgs e)
        {
            frmAbout fAb;
            // show the About box 
            fAb = new frmAbout();
            fAb.ShowDialog();
        }

        private void mnuEditUndo_Click(object sender, EventArgs e)
        {
            rtfMain.Undo();
        }

        private void mnuEditRedo_Click(object sender, EventArgs e)
        {
            rtfMain.Redo(); 
        }

        

       

    }
}
