///****************************************************************************
//'*
//'*  Projet       : DLMS With LTCT
//'*
//'*  Component    : MMP
//'*
//'*  Module       : DLMSInterfaceClass
//'*
//'*  Environment  : Visual Studio 2008 - C#.net
//'*
//'*------+----------+------------------------------------------------------------
//'*Vers |   Date    |    Programmer and Comments
//'*------+----------+------------------------------------------------------------
//'* 1.00 | 10/08/09 | Dhirendra Singh: creation.
//'*------+----------+------------------------------------------------------------
//'*      |          | XXXXX: Change Details
//'******************************************************************************/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.XPath;
using System.Xml;
using System.IO;
using Utilities;
 

namespace APP_3Phase
{
    public partial class DLMSInterfaceClass : Form
    {
        DataSet ds = null;
        long oldrows = 0;
        BindingSource filteredAttributeBS = null;
        BindingSource filteredOBISBS = null;
        BindingSource filteredAttributeBSNew = null;
        BindingSource filteredOBISBSNew = null;
        public DLMSInterfaceClass()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void DLMSInterfaceClass_Load(object sender, EventArgs e)
        {
            try
            {

                FillDLMSInterfaceGrid();
                dGVDLMSInterface.Columns[0].ReadOnly = true;
                //this.territoriesTableAdapter.Fill(this.northwindDataSet.Territories);
                //this.regionTableAdapter.Fill(this.northwindDataSet.Region);
                // Setup BindingSource for filtered view.
                filteredAttributeBS = new BindingSource();
                DataView dvAttribute = new DataView(ds.Tables[1]);
                filteredAttributeBS.DataSource = dvAttribute;
                filteredAttributeBSNew = new BindingSource();
                filteredAttributeBSNew.DataSource = dvAttribute;
                filteredOBISBS = new BindingSource();
                DataView dvOBIS = new DataView(ds.Tables[2]);
                filteredOBISBS.DataSource = dvOBIS;
                filteredOBISBSNew = new BindingSource();
                filteredOBISBSNew.DataSource = dvOBIS;
                ParseTheXML();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
       
        
////        private void dt_RowDeleting(object sender, DataRowChangeEventArgs e)
////{
////DialogResult ret = MessageBox.Show("Are you sure?", "Data Grid",
////MessageBoxButtons.YesNo, MessageBoxIcon.Hand);
////if (ret != DialogResult.Yes)
////{
////if (e.Action == DataRowAction.Delete)
////{
////((DataTable)sender).RejectChanges();
//////??? }
////}
////}}

  
 

        //'******************************************************************************
        //'
        //'  NAME     : FillDLMSInterfaceGrid
        //'
        //'  INPUT    : None
        //'
        //'  OUTPUT   : Open the xml file and fill the data grid
        //'
        //'  PURPOSE  : Filling DLMS Interface Grid from Xml file.
        //'
        //'*******************************************************************************

      private void FillDLMSInterfaceGrid()
        {
            try
            {
                ds = new DataSet();
                XPathNavigator nav;
                XPathDocument docNav;

                string path = "";
                //if (GlobalVariable.Instance.g_iMeterType == GlobalVariable.Instance.g_iHTCT_3P4W_5A)
                //{
                //    path = AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + "DLMSInterfaceClass_HTCT_MEGA.xml";
                //}
                //else
                //{
                //    path = AppDomain.CurrentDomain.BaseDirectory + @"\Configuration\" + "DLMSInterfaceClass.xml";
                //}

                string tempStr = string.Empty;

                DataTable tabInterfaceClass = new DataTable("tabInterfaceClass");
                tabInterfaceClass.Columns.Add("classID");
                tabInterfaceClass.Columns.Add("Name");
                tabInterfaceClass.Columns.Add("AttributeCount");

                DataTable tabAttributeClass = new DataTable("tabAttributeClass");
                tabAttributeClass.Columns.Add("transID");
                tabAttributeClass.Columns.Add("classID");
                tabAttributeClass.Columns.Add("className");
                tabAttributeClass.Columns.Add("AttributeID");
                tabAttributeClass.Columns.Add("AttributeName");

                DataTable tabOBISClass = new DataTable("tabOBISClass");
                tabOBISClass.Columns.Add("transID");
                tabOBISClass.Columns.Add("classID");
                tabOBISClass.Columns.Add("className");
                tabOBISClass.Columns.Add("OBISParamCode");
                tabOBISClass.Columns.Add("OBISParamName");

                ds.Tables.Add(tabInterfaceClass);
                ds.Tables.Add(tabAttributeClass);
                ds.Tables.Add(tabOBISClass);


                //XPathNodeIterator NodeIter;
                //XPathExpression expr;

                //Open the XML
                docNav = new XPathDocument(path);
                nav = docNav.CreateNavigator();
                nav.MoveToRoot();
                nav.MoveToFirstChild();
                nav.MoveToFirstChild();

                //Move to the first child node (comment field).
                //nav.MoveToFirstChild();

                do
                {
                    //Find the first element.
                    if (nav.NodeType == XPathNodeType.Element)
                    {
                        if (nav.Name == "LTCT_3Phase")
                        {
                            //Determine whether children exist.
                            if (nav.HasChildren == true)
                            {
                                //Move to the first child.
                                nav.MoveToFirstChild();

                                //Loop through all of the children.
                                do
                                {
                                    //Check for Class attributes.
                                    if (nav.Name == "Class" && nav.HasAttributes == true)
                                    {
                                        DataRow row = tabInterfaceClass.NewRow();

                                        row["classID"] = nav.GetAttribute("ID", nav.NamespaceURI);
                                        row["Name"] = nav.GetAttribute("Name", nav.NamespaceURI);
                                        row["AttributeCount"] = nav.GetAttribute("AttributeCount", nav.NamespaceURI);

                                        tabInterfaceClass.Rows.Add(row);

                                        //Check for Attribute node and OBIS node
                                        if (nav.HasChildren == true)
                                        {
                                            //Move to the first child.
                                            nav.MoveToFirstChild();



                                            //get SNAPSHOT attributes
                                            //DataRow rowTemp = tabTamperCondition.NewRow();
                                            //rowTemp["transID"] = row["transID"];
                                            //rowTemp["tamperCode"] = row["tamperCode"];
                                            //rowTemp["SNo"] = row["transID"];

                                            //tabTamperCondition.Columns.Add("SNo");
                                            //tabTamperCondition.Columns.Add("Description");
                                            //tabTamperCondition.Columns.Add("Value");

                                            do
                                            {
                                                if (nav.HasAttributes == true)
                                                {

                                                    if (nav.Name == "Attribute")
                                                    {
                                                        DataRow rowTemp = tabAttributeClass.NewRow();

                                                        rowTemp["transID"] = 1;
                                                        rowTemp["classID"] = row["classID"];
                                                        rowTemp["className"] = row["Name"];
                                                        rowTemp["AttributeID"] = nav.GetAttribute("ID", nav.NamespaceURI);
                                                        rowTemp["AttributeName"] = nav.GetAttribute("Description", nav.NamespaceURI);
                                                        tabAttributeClass.Rows.Add(rowTemp);
                                                    }
                                                    else if (nav.Name == "OBIS")
                                                    {
                                                        DataRow rowTemp = tabOBISClass.NewRow();

                                                        rowTemp["transID"] = 1;
                                                        rowTemp["classID"] = row["classID"];
                                                        rowTemp["className"] = row["Name"];
                                                        rowTemp["OBISParamCode"] = nav.GetAttribute("ParamCode", nav.NamespaceURI);
                                                        rowTemp["OBISParamName"] = nav.GetAttribute("ParamName", nav.NamespaceURI);
                                                        tabOBISClass.Rows.Add(rowTemp);
                                                    }
                                                }

                                                //DataRow rowTemp = tabTamperCondition.NewRow();

                                            } while (nav.MoveToNext());

                                        }
                                        nav.MoveToParent();
                                    }

                                } while (nav.MoveToNext());
                            }
                        }//end of D5 if condition
                    }
                } while (nav.MoveToNext());


                foreach (DataRow row in ds.Tables["tabInterfaceClass"].Rows)
                {
                    Class.Items.Add(row["Name"]);
                }
                //Setup BindingSource for filtered view.
                //filteredAttributeBS = new BindingSource();
                //DataView dv = new DataView(ds.Tables["tabAttributeClass"]);
                // filteredAttributeBS.DataSource = dv;

            }
            catch (Exception)
            {
                throw;
            }
        } 

      //'******************************************************************************
        //'
        //'  NAME     : ParseTheXML
        //'
        //'  INPUT    : None
        //'
        //'  OUTPUT   :  Open the Previously Save Xml file
        //'
        //'  PURPOSE  : Select the Xml file from Open Dialog Box and Parse Xml to open file
        //'
        //'*******************************************************************************
        
        
      private void ParseTheXML()
        {
            DataTable dt = new DataTable();
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
            DialogResult result = openFileDialog1.ShowDialog();
            if (result == DialogResult.OK)
            {
                string path = openFileDialog1.FileName;
                XmlTextReader textReader = new XmlTextReader(path);
                textReader.WhitespaceHandling = WhitespaceHandling.None;
                DataTable tablegrd = new DataTable("tablegrd");
                tablegrd.Columns.Add("SNO");
                tablegrd.Columns.Add("ClassID");
                tablegrd.Columns.Add("ClassName");
                tablegrd.Columns.Add("AttributeID");
                tablegrd.Columns.Add("Attributename");
                tablegrd.Columns.Add("OBISParamCode");
                tablegrd.Columns.Add("OBISParamName");
                string elamaneName = "";
                DataRow dr = null;
                bool flagnewrow = true;
                while (textReader.Read())
                {
                    XmlNodeType nType = textReader.NodeType;
                    // if node type is an element
                    if (nType == XmlNodeType.Element)
                    {
                        elamaneName = textReader.Name.ToString().Replace("\r\t", "").Replace("\t", "");
                    }
                    // if node type is an text
                    if (nType == XmlNodeType.Text)
                    {
                        if (elamaneName.IndexOf("SNO") > -1)
                        {
                            if (flagnewrow == true)
                            {
                                dr = tablegrd.NewRow();
                            }
                            else
                            {
                                tablegrd.Rows.Add(dr);
                                dr = tablegrd.NewRow();
                            }
                            flagnewrow = false;
                            dr["SNO"] = textReader.Value.ToString().Replace("\r\t", "").Replace("\t", "");
                        }
                        else if (elamaneName.IndexOf("CLASS") > -1)
                        {
                            DataRow[] drv = ds.Tables["tabAttributeClass"].Select("classId=" + textReader.Value.ToString().Replace("\r\t", "").Replace("\t", ""));
                            dr["ClassID"] = textReader.Value.ToString().Replace("\r\t", "").Replace("\t", "");
                            dr["ClassName"] = (drv.Length > 0 ? drv[0]["className"].ToString() : "");
                        }
                        else if (elamaneName.IndexOf("OBISCODE") > -1)
                        {
                            string obcode = textReader.Value.ToString().Replace("\r\t", "").Replace("\t", "");
                            obcode = obcode.Trim().Substring(0, 17);


                            DataRow[] drv = ds.Tables["tabOBISClass"].Select("OBISParamCode='" + obcode + "'");
                            dr["OBISParamCode"] = obcode;
                            dr["OBISParamName"] = (drv.Length > 0 ? drv[0]["OBISParamName"].ToString() : "");


                        }
                        else if (elamaneName.IndexOf("ATTRIBUTE") > -1)
                        {
                            DataRow[] drv = ds.Tables["tabAttributeClass"].Select("AttributeID=" + textReader.Value.ToString().Replace("\r\t", "").Replace("\t", ""));
                            dr["AttributeID"] = textReader.Value.ToString().Replace("\r\t", "").Replace("\t", "");
                            dr["Attributename"] = (drv.Length > 0 ? drv[0]["AttributeName"].ToString() : "");
                            tablegrd.Rows.Add(dr);
                            flagnewrow = true;
                            oldrows++;
                        }


                    }
                    // if node type is an element
                    if (nType == XmlNodeType.EndElement)
                    {
                        elamaneName = "";
                    }
                }
                textReader.Close();
                oldrows = 0;
                dGVDLMSInterface.Rows.Clear();
                for (int i = 0; i < tablegrd.Rows.Count; i++)
                {
                    dGVDLMSInterface.Rows.Add();
                    dGVDLMSInterface.Rows[i].Cells[0].Value = int.Parse(tablegrd.Rows[i]["SNO"].ToString());
                    dGVDLMSInterface.Rows[i].Cells[1].Value = tablegrd.Rows[i]["ClassName"].ToString();
                    DataGridViewComboBoxCell dgcb = (DataGridViewComboBoxCell)dGVDLMSInterface[2, i];
                    dgcb.DataSource = filteredAttributeBSNew;
                    dgcb.DisplayMember = "AttributeName";
                    dGVDLMSInterface.Rows[i].Cells[2].Value = tablegrd.Rows[i]["Attributename"].ToString();
                    dgcb = (DataGridViewComboBoxCell)dGVDLMSInterface[3, i];
                    dgcb.DataSource = filteredOBISBSNew;
                    dgcb.DisplayMember = "OBISParamName";
                    dGVDLMSInterface.Rows[i].Cells[3].Value = tablegrd.Rows[i]["OBISParamName"].ToString();
                    dGVDLMSInterface.Rows[i].Cells[4].Value = tablegrd.Rows[i]["ClassID"].ToString();
                    dGVDLMSInterface.Rows[i].Cells[5].Value = tablegrd.Rows[i]["AttributeID"].ToString();
                    dGVDLMSInterface.Rows[i].Cells[6].Value = tablegrd.Rows[i]["OBISParamCode"].ToString();
                    oldrows++;
        
                }
            }
        }

 
      //private void dGVDLMSInterface_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        //{
        //    ActiveCellCol = e.ColumnIndex;
        //    ActiveCellRow = e.RowIndex;
        //    //dGVDLMSInterface.Rows[0].Cells[1].ReadOnly = true ;

        //}




        ////private void dGVDLMSInterface_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        ////{
          
        ////    ComboBox cbx;

        ////    if (ActiveCellCol == 2)
        ////    {
        ////        string expr = "className = '" + dGVDLMSInterface.Rows[ActiveCellRow].Cells[1].Value.ToString() + "'";
        ////        cbx = (ComboBox)e.Control;
        ////        DataRow[] rows = ds.Tables[1].Select(expr);
        ////        cbx.DataSource = ds.Tables[1].Select(expr);
        ////        cbx.DisplayMember = ds.Tables[1].Columns[4].Caption;

        ////        //dGVDLMSInterface.R
        ////        DataGridViewComboBoxCell dgcb = (DataGridViewComboBoxCell)dGVDLMSInterface[ActiveCellCol, ActiveCellRow];
        ////        //dgcb.DataSource = filteredAttributeBS
        ////    }
        ////}
        //private DataGridView dGVDLMSInterface = new DataGridView();

    ////    private void AddColorColumn()
    ////    {
    ////        DataGridViewComboBoxColumn comboBoxColumn =
    ////            new DataGridViewComboBoxColumn();
    ////        comboBoxColumn.Items.AddRange(
    ////            Color.Red, Color.Yellow, Color.Green, Color.Blue);
    ////        comboBoxColumn.ValueType = typeof(Color);
    ////        dGVDLMSInterface.Columns.Add(comboBoxColumn);
    ////        dGVDLMSInterface.EditingControlShowing +=
    ////            new DataGridViewEditingControlShowingEventHandler(
    ////            dGVDLMSInterface_EditingControlShowing);
    ////    }

         
 
 
    
        //////private void dGVDLMSInterface_EditingControlShowing(object sender,DataGridViewEditingControlShowingEventArgs e)
        //////{
        //////    ComboBox combo = e.Control as ComboBox;
        //////    if (combo != null)
        //////    {
        //////        // Remove an existing event-handler, if present, to avoid 
        //////        // adding multiple handlers when the editing control is reused.
        //////        combo.SelectedIndexChanged -=
        //////            new EventHandler(ComboBox_SelectedIndexChanged);

        //////        // Add the event handler. 
        //////        combo.SelectedIndexChanged +=
        //////            new EventHandler(ComboBox_SelectedIndexChanged);

        //////    }
        //////}

        //////private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        //////{
        //////    ((ComboBox)sender).BackColor = (Color)((ComboBox)sender).SelectedItem;
        //////}

       
      private void dGVDLMSInterface_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            
            if (e.ColumnIndex == Attribute.Index)
            {
                if (this.dGVDLMSInterface[e.ColumnIndex - 1, e.RowIndex].Value != null)
                {
                    // Set the combobox cell datasource to the filtered BindingSource
                    DataGridViewComboBoxCell dgcb = (DataGridViewComboBoxCell)dGVDLMSInterface[e.ColumnIndex, e.RowIndex];
                    dgcb.DataSource = filteredAttributeBS;
                    dgcb.ValueMember = "AttributeName";
                    dgcb.DisplayMember = dgcb.ValueMember;
                    // Filter the BindingSource based upon the region selected

                    string expr = "className = '" + this.dGVDLMSInterface[e.ColumnIndex - 1, e.RowIndex].Value.ToString() + "'";
                    this.filteredAttributeBS.Filter = expr;

                    

                }
            }
            else if (e.ColumnIndex == OBISCode.Index)
            {
                if (this.dGVDLMSInterface[e.ColumnIndex - 2, e.RowIndex].Value != null)
                {
                  
                    
                    // Set the combobox cell datasource to the filtered BindingSource
                    DataGridViewComboBoxCell dgcb = (DataGridViewComboBoxCell)dGVDLMSInterface[e.ColumnIndex, e.RowIndex];
            
                    dgcb.DataSource = filteredOBISBS;
                   // filteredOBISBS.RemoveFilter();

                    dgcb.ValueMember = "OBISParamName";
                    dgcb.DisplayMember = dgcb.ValueMember; // "OBISParamName";
             
                    // Filter the BindingSource based upon the region selected
              
                     
                  string expr = "className = '" + this.dGVDLMSInterface[e.ColumnIndex - 2, e.RowIndex].Value.ToString() + "'";
                  this.filteredOBISBS.Filter = expr;
                  
                  
                 
                }
                
                }
         
     

        }
      

        private void dGVDLMSInterface_CellEndEdit(object sender, DataGridViewCellEventArgs e)
      {
           
            
            string expr = "";
            DataRow[] row = null;

            //update hidden textboxes in datagridview with Class ID
            if (dGVDLMSInterface.Rows[e.RowIndex].Cells["Class"].Value != null)
            {
                expr = "Name = '" + dGVDLMSInterface.Rows[e.RowIndex].Cells["Class"].Value.ToString() + "'";
                row = ds.Tables[0].Select(expr);
                if (row.Length > 0)
                {
                    dGVDLMSInterface.Rows[e.RowIndex].Cells["_classID"].Value = row[0][0];
                }
            }

            if (e.ColumnIndex == this.Attribute.Index)
            {
                // Reset combobox cell to the unfiltered BindingSource
                DataGridViewComboBoxCell dgcb = (DataGridViewComboBoxCell)dGVDLMSInterface[e.ColumnIndex, e.RowIndex];
                dgcb.DataSource = filteredAttributeBS; //unfiltered
                this.filteredAttributeBS.RemoveFilter();

                //update hidden textboxes in datagridview with Attribute ID
                if (dGVDLMSInterface.Rows[e.RowIndex].Cells["Attribute"].Value != null)
                {
                    expr = "AttributeName = '" + dGVDLMSInterface.Rows[e.RowIndex].Cells["Attribute"].Value.ToString() + "' AND className = '" + dGVDLMSInterface.Rows[e.RowIndex].Cells["Class"].Value.ToString() + "' ";
                    row = ds.Tables[1].Select(expr);
                    if (row.Length > 0)
                    {
                        dGVDLMSInterface.Rows[e.RowIndex].Cells["_attributeID"].Value = row[0][3];
                    }
                }
            }

            else if (e.ColumnIndex == this.OBISCode.Index)
            {
                // Reset combobox cell to the unfiltered BindingSource
                DataGridViewComboBoxCell dgcb = (DataGridViewComboBoxCell)dGVDLMSInterface[e.ColumnIndex, e.RowIndex];
                dgcb.DataSource = filteredOBISBS; //unfiltered
                this.filteredOBISBS.RemoveFilter();

                //update hidden textboxes in datagridview with OBIS Code
                if (dGVDLMSInterface.Rows[e.RowIndex].Cells["OBISCode"].Value != null)
                {
                    expr = "OBISParamName = '" + dGVDLMSInterface.Rows[e.RowIndex].Cells["OBISCode"].Value.ToString() + "'";
                    row = ds.Tables[2].Select(expr);
                    if (row.Length > 0)
                    {
                        dGVDLMSInterface.Rows[e.RowIndex].Cells["_obisCode"].Value = row[0][3];
                    }
                }
            }
             ////dGVDLMSInterface.Refresh();
        }
        //////////private void ComboStartEditing(object sender, EventArgs e)
        //////////{
        //////////    // Enter edit mode.
        
        //////////   bool edit = true;
          
        //////////    base.ColumnStartedEditing((Control)sender);
        //////////    DataGrid dataGrid = this.DataGridTableStyle.DataGrid;
        //////////    CurrencyManager cm = (CurrencyManager)dataGrid.BindingContext[dataGrid.DataSource, dataGrid.DataMember];
        //////////    Commit(cm, dataGrid.CurrentCell.RowNumber);
        //////////    ComboHide(sender, e);
        
        //////////} // ComboStartEditing

        private void dGVDLMSInterface_DataError(object sender, DataGridViewDataErrorEventArgs anError)
        {

            ////MessageBox.Show("Error happened " + anError.Context.ToString());

            ////if (anError.Context == DataGridViewDataErrorContexts.Commit)
            ////{
            ////    MessageBox.Show("Commit error");
            ////}
            ////if (anError.Context == DataGridViewDataErrorContexts.CurrentCellChange)
            ////{
            ////    MessageBox.Show("Cell change");
            ////}
            ////if (anError.Context == DataGridViewDataErrorContexts.Parsing)
            ////{
            ////    MessageBox.Show("parsing error");
            ////}
            ////if (anError.Context == DataGridViewDataErrorContexts.LeaveControl)
            ////{
            ////    MessageBox.Show("leave control error");
            ////}

            ////if ((anError.Exception) is ConstraintException)
            ////{
            ////    DataGridView view = (DataGridView)sender;
            ////    view.Rows[anError.RowIndex].ErrorText = "an error";
            ////    view.Rows[anError.RowIndex].Cells[anError.ColumnIndex].ErrorText = "an error";

            ////    anError.ThrowException = false;
            ////}
            // dGVDLMSInterface_CellEndEdit(sender, e);
            // Do not remove this code 
            // DataError event is fired when combobox in grid doesnt contain any value when it is databound
        }


        private void btnGenerate_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
            saveFileDialog1.FilterIndex = 1;
            saveFileDialog1.RestoreDirectory = true;
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                if (GenerateXMLFile(saveFileDialog1.FileName) == true)
                {
                    MessageBox.Show("File was generated successfully.", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error in generating file. \r\n\r\n", "PowerTool", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //'******************************************************************************
        //'
        //'  NAME     :  GenerateXMLFile
        //'
        //'  INPUT    : filename
        //'
        //'  OUTPUT   :  Create a Xml File
        //'
        //'  PURPOSE  :  Generate Xml file and save particular file at desire location
        //'
        //'*******************************************************************************

       
        private bool GenerateXMLFile(string filename)
        {
            XmlTextWriter OBISCodeXMLWriter = null;
           try
            {
                if (dGVDLMSInterface.Rows.Count == 1)
                {
                    return false;
                }

                //read and filter the raw data 
                if (File.Exists(filename))
                {
                    if (FileIsLocked(filename) == false)
                    {
                        File.Delete(filename);
                    }
                }
                OBISCodeXMLWriter = new XmlTextWriter(filename, null);
                OBISCodeXMLWriter.Flush();
                OBISCodeXMLWriter.Formatting = Formatting.Indented;
                int i = 0;
                OBISCodeXMLWriter.WriteStartDocument();                //Start the document
                OBISCodeXMLWriter.WriteStartElement("DLMS");
               foreach (DataGridViewRow row in dGVDLMSInterface.Rows)
                {
                    i++;
                  //Write SNO element
                    OBISCodeXMLWriter.WriteStartElement("SNO");
                    OBISCodeXMLWriter.WriteString(i.ToString());
                    OBISCodeXMLWriter.WriteEndElement();
                  //Write CLASS element
                    OBISCodeXMLWriter.WriteStartElement("CLASS");
                    if (row.Cells["_classID"].Value != null)
                    {
                        OBISCodeXMLWriter.WriteString(row.Cells["_classID"].Value.ToString());
                    }
                    OBISCodeXMLWriter.WriteEndElement();

                   //Write OBISCODE
                    OBISCodeXMLWriter.WriteStartElement("OBISCODE");
                    if (row.Cells["_obisCode"].Value != null)
                    {
                        OBISCodeXMLWriter.WriteString(row.Cells["_obisCode"].Value.ToString());
                    }
                    OBISCodeXMLWriter.WriteEndElement();
                   
                    //Write ATTRIBUTE
                    OBISCodeXMLWriter.WriteStartElement("ATTRIBUTE");
                    if (row.Cells["_attributeID"].Value != null)
                    {
                        OBISCodeXMLWriter.WriteString(row.Cells["_attributeID"].Value.ToString());
                        OBISCodeXMLWriter.WriteEndElement();
                    }
                }
               OBISCodeXMLWriter.WriteEndElement();
               OBISCodeXMLWriter.WriteEndDocument();
                return true;
               }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            finally
            {
                if (OBISCodeXMLWriter != null)
                {
                    OBISCodeXMLWriter.Flush();                             //flush the writer
                    OBISCodeXMLWriter.Close();
                }
            }
        }


        //check whether is file is locked
        private bool FileIsLocked(string strFullFileName)
        {
            bool blnReturn = false;
            System.IO.FileStream fs = null;

            try
            {
                fs = System.IO.File.Open(strFullFileName, FileMode.OpenOrCreate, FileAccess.Read, FileShare.None);
                fs.Close();
            }
            catch (IOException)
            {
                blnReturn = true;
            }

            return blnReturn;
        }

        private void dGVDLMSInterface_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
           dGVDLMSInterface.Rows[e.RowIndex].Cells[0].Value = e.RowIndex + 1;
        }

        

      

    
     

        

       

 }
}

