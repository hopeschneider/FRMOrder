using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CopperCrafts;

//FORM: FRMVendor.cs
//PURPOSE: This form is designed to manage the vendor dialog form for Copperleaf Crafts,
// which allows users to view and edit vendor details (contact information and payment history).
//INPUT: Vendor information from textboxes (TXTVendor, TXTAddress, TXTCity, TXTState, TXTZip,
// TXTPhoneNumber, TXTSalesYTD, TXTSalesRep, TXTComment), and default discount selections from CBXDiscount.
//PROCESS: Load vendor records from Vedors.xml by way of the VendorDB.cs class, validates data modifications
// using Validator.cs, tracks unsaved changes, and saves updates back to the XML file.
// Then user can decided to save changes or move between vendors: 
// BTNNextVendor_Click, BTNPrevVendor_Click, BTNSave_Click, BTNClose_Click. 
//OUTPUT: 1. Displays vendor information in textboxes and comboboxes for editing.
//        2. Saves updated vendor information to Vendors.xml when the user clicks the Save button.
//        3. Validation error messages or unsaved data prompts are displayed in message boxes when necessary.
//HONOR CODE: “On my honor, as an Aggie, I have neither given
// nor received unauthorized aid on this academic
// work.”

namespace FRMOrder
{
    public partial class FRMVendor : Form
    {
        public FRMVendor()
        {
            InitializeComponent();
        }

        // Stores the list of vendors 
        List<Vendor> lstVendors = new List<Vendor>();

        //Keeps track of the selected vendor 
        int intVendorIndex = 0;

        #region Form Initialization and Display

        /// <summary>
        /// Loads  the vendor information when the form is opened.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FRMVendor_Load(object sender, EventArgs e)
        {
            //This loads the vendor from the XML file
            lstVendors = VendorDB.GetVendors();

            //Displays the first vendor
            DisplayVendor();

        }

        /// <summary>
        /// This method displays the vendor information.
        /// </summary>
        private void DisplayVendor()
        {
            //Displays the vendors information
            TXTVendor.Text = lstVendors[intVendorIndex].Name;
            TXTAddress.Text = lstVendors[intVendorIndex].Address;
            TXTCity.Text = lstVendors[intVendorIndex].City;
            TXTState.Text = lstVendors[intVendorIndex].State;
            TXTZip.Text = lstVendors[intVendorIndex].Zip;
            TXTPhoneNumber.Text = lstVendors[intVendorIndex].Phone;
            TXTSalesYTD.Text = lstVendors[intVendorIndex].YTD.ToString();
            TXTSalesRep.Text = lstVendors[intVendorIndex].Contact;
            TXTComment.Text = lstVendors[intVendorIndex].Comment;
            CBXDiscount.Text = lstVendors[intVendorIndex].DefaultDiscount.ToString();

        }

        #endregion

        #region Data Validation

        /// <summary>
        /// This method validates all required vendor information 
        /// and displays a message box if any validation errors are found.
        /// </summary>
        /// <returns></returns>
        private bool IsValidData()
        {
            string strMessage = "";

            //Checks to make sure required vendor information is present
            strMessage += Validator.IsPresent(TXTVendor.Text, "Vendor Name");
            strMessage += Validator.IsPresent(TXTAddress.Text, "Address");
            strMessage += Validator.IsPresent(TXTCity.Text, "City");
            strMessage += Validator.IsPresent(TXTState.Text, "State");
            strMessage += Validator.IsPresent(TXTSalesRep.Text, "Sales Representative");

            //Validates the ZIPcode, phone number, and sales YTD    
            strMessage += Validator.IsValidZipCode(TXTZip.Text);
            strMessage += Validator.IsValidPhoneNumber(TXTPhoneNumber.Text);
            strMessage += Validator.IsValidSalesYTD(TXTSalesYTD.Text);

            //Checks to make sure default discount is selected
            strMessage += Validator.IsPresent(CBXDiscount.Text, "Default Discount");

            //Displays validation erros in a single message box
            if (strMessage != "")
            {
                MessageBox.Show(strMessage, "Entry Error");
                return false;
            }
            return true;
        }

        #endregion

        #region Record Navigation

        /// <summary>
        /// Displays the next vendor in the list when the Next Vendor button is clicked.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BTNNextVendor_Click(object sender, EventArgs e)
        {
            //Checks for any unsaved changes before moving to the next vendor
            if (CheckedChanges())
            {
                //Moves to the next vendor in the list
                intVendorIndex++;

                //Returns to the first vendor if the end of the list is reached
                if (intVendorIndex >= lstVendors.Count)
                {
                    intVendorIndex = 0; //Resets the index to the first vendor
                }

                //Displays the selected vendor
                DisplayVendor();
            }
        }

        /// <summary>
        /// Displays the previous vendor in the list.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BTNPrevVendor_Click(object sender, EventArgs e)
        {
            //Checks for any unsaved changes before moving to the previous vendor
            if (CheckedChanges())
            {
                //Moves to the previous vendor
                intVendorIndex = intVendorIndex - 1;

                //Returns to the last vendor in the list if the beginning of the list is reached
                if (intVendorIndex < 0)
                {
                    intVendorIndex = lstVendors.Count - 1; //Resets the index to the last vendor
                }

                //Displays the selected vendor
                DisplayVendor();
            }
        }

        #endregion

        #region Save and Unsaved Changes

        /// <summary>
        /// Validates and saves the vendor information.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BTNSave_Click(object sender, EventArgs e)
        {
            //Checks if the vendor information is valid
            if (IsValidData())
            {
                //Saves the vendor information
                SaveVendor();
            }
        }

        /// <summary>
        /// This method saves the vendor information to the XML file.
        /// </summary>
        private void SaveVendor()
        {
            //This updates the selected vendor's information
            lstVendors[intVendorIndex].Name = TXTVendor.Text;
            lstVendors[intVendorIndex].Address = TXTAddress.Text;
            lstVendors[intVendorIndex].City = TXTCity.Text;
            lstVendors[intVendorIndex].State = TXTState.Text;
            lstVendors[intVendorIndex].Zip = TXTZip.Text;
            lstVendors[intVendorIndex].Phone = TXTPhoneNumber.Text;
            lstVendors[intVendorIndex].YTD = Convert.ToDecimal(TXTSalesYTD.Text);
            lstVendors[intVendorIndex].Contact = TXTSalesRep.Text;
            lstVendors[intVendorIndex].Comment = TXTComment.Text;
            lstVendors[intVendorIndex].DefaultDiscount = Convert.ToInt32(CBXDiscount.Text);

            //This saves the updated vendor information to the XML file
            VendorDB.SaveVendors(lstVendors);
        }

        /// <summary>
        /// This method checks if any of the vendor information has been changed.
        /// </summary>
        /// <returns></returns>
        private bool HasChanges()
        {
            //This checks whether any changes to the vendor inforamation have been made.
            if (TXTVendor.Text != lstVendors[intVendorIndex].Name ||
                TXTAddress.Text != lstVendors[intVendorIndex].Address ||
                TXTCity.Text != lstVendors[intVendorIndex].City ||
                TXTState.Text != lstVendors[intVendorIndex].State ||
                TXTZip.Text != lstVendors[intVendorIndex].Zip ||
                TXTPhoneNumber.Text != lstVendors[intVendorIndex].Phone ||
                TXTSalesYTD.Text != lstVendors[intVendorIndex].YTD.ToString() ||
                TXTSalesRep.Text != lstVendors[intVendorIndex].Contact ||
                TXTComment.Text != lstVendors[intVendorIndex].Comment ||
                CBXDiscount.Text != lstVendors[intVendorIndex].DefaultDiscount.ToString())
            {
                return true; //Changes have been made
            }
            return false; //No changes have been made
        }

        /// <summary>
        /// This method checks for any unsaved changes and prompts the user to save them before moving 
        /// to the next or previous vendor.
        /// </summary>
        /// <returns></returns>
        private bool CheckedChanges()
        {
            //Checks if vendor information has changed and prompts the user to save changes if any have been made.
            if (HasChanges())
            {
                //Ask user if they want to save changes
                DialogResult result = MessageBox.Show("Do you want to save your changes?",
                                                      "Unsaved Changes", MessageBoxButtons.YesNoCancel);

                //Valiates and saves the changes
                if (result == DialogResult.Yes)
                {
                    if (IsValidData())
                    {
                        SaveVendor(); //Changes saved
                        return true;
                    }
                    else
                    {
                        return false; //Changes not saved 
                    }
                }
                //Cancels the close operation if the user selects Cancel
                else if (result == DialogResult.Cancel)
                {
                    return false; //Changes not saved
                }
            }
            return true; // Changges saved
        }

        #endregion

        #region Close Button

        /// <summary>
        /// This closed the form when the Close button is clicked.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BTNClose_Click(object sender, EventArgs e)
        {
            Close(); //Closes the form
        }

        /// <summary>
        /// Intercepts form closing events to prompt for unsaved changes before allowing the form to close. 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FRMVendor_FormClosing(object sender, FormClosingEventArgs e)
        {
            //Checks for any unsaved changes before closing the form
            if (!CheckedChanges())
            {
                e.Cancel = true; //Cancels the close operation
            }
        }

        #endregion
    }

}

