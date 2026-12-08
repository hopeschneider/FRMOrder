using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

// FORM: FRMInventory.cs
// PURPOSE: This form is designed to manage an inventory of ingredients used to create products. 
// It displays the current inventory levels of each ingredient and allows the user to view the available quantities. 
// The form is part of the FRMOrder application, which handles adding new product information and order processing.
// INPUT: Ingredient names and quantities loaded from the InventoryData.cs class. 
// PROCESS: DisplayInventory(), FRMInventory_Load, and BTNClose_Click
// OUTPUT: Fromatted list of ingredients and their available quantities displayed in the ListBox control.
// HONORCODE: “On my honor, as an Aggie, I have neither given nor received unauthorized aid on this academic work.”

namespace FRMOrder
{
    public partial class FRMInventory : Form
    {
        public FRMInventory()
        {
            InitializeComponent();
        }

        #region Inventory Display Methods

        /// <summary>
        /// This clears the listbox before displaying anything.
        /// It also loops through the ingredients and displays them.
        /// </summary>
        private void DisplayInventory()
        {
            // Clears the ListBox before displaying inventory
            LBXInventory.Items.Clear();

            // Loops through all eleven ingredients
            for (int i = 0; i < InventoryData.strIngredientNames.Length; i++)
            {
                // Gets the ingredient name and available quantity
                string strIngredients = InventoryData.strIngredientNames[i];
                decimal decQuantity = InventoryData.decIngredientInventories[i];

                // Displays the ingredient and quantity in the ListBox
                LBXInventory.Items.Add(strIngredients.PadRight(20) + decQuantity.ToString().PadLeft(16));
            }
        }
        #endregion

        #region Event Handlers

        /// <summary>
        /// This displays the inventory when loaded.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FRMInventory_Load(object sender, EventArgs e)
        {
            DisplayInventory();
        }

        


        /// <summary>
        /// This button closes the form. 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BTNClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        #endregion
    }
}