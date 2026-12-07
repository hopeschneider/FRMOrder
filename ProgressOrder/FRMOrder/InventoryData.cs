using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// PURPOSE: Stores and manages ingredient inventory.
// INPUT: Selected product index and order quantity.
// PROCESS: Calculates and deducts ingredients used in each order.
// OUTPUT: Updated ingredient inventory quantities.
// HONOR CODE: “On my honor, as an Aggie, I have neither given
// nor received unauthorized aid on this academic
// work.”

namespace FRMOrder
{
    /// <summary>
    /// Stores ingredient inventory and product recipes.
    /// </summary>
    internal class InventoryData
    {
        #region Inventory Arrays
        public static string[] strIngredientNames =
            {
                "Dye", "Hardware", "Felt Lining", "Pigment",
                "Cotton", "Wood", "Clay", "Wax", "Glass",
                "Yarn", "Leather"
                };

                // Available ingredient inventory
                public static decimal[] decIngredientInventories =
                {
                50m, 150m, 120m, 165m, 220m,
                200m, 500m, 700m, 800m, 2000m, 650m
                };

                // Rows = ingredients, columns = products
                private static decimal[,] decProductRecipes =
                {
                { 0m, 0m, 0.5m, 0m, 3m, 1m },
                { 4m, 0m, 0m, 0m, 0m, 1m },
                { 3m, 0m, 0m, 0m, 0m, 2m },
                { 0m, 4m, 0m, 7m, 0m, 0m },
                { 0m, 0m, 1m, 0m, 10m, 0m },
                { 6m, 0m, 0m, 0m, 0m, 0m },
                { 0m, 8m, 0m, 0m, 0m, 0m },
                { 0m, 0m, 16m, 0m, 0m, 0m },
                { 3m, 0m, 0m, 20m, 0m, 0m },
                { 0m, 0m, 0m, 0m, 60m, 0m },
                { 5m, 0m, 0m, 0m, 0m, 20m }
                };

        #endregion

        #region Inventory Methods
        /// <summary>
        /// Deducts ingredients from inventory based on the
        /// selected product and quantity ordered.
        /// </summary>
        public static void DeductIngredients(int intProductIndex, int intQuantity)
        {
            // Loops through all 11 ingredients
            for (int i = 0; i < strIngredientNames.Length; i++)
            {
                // Calculates the amount of each ingredient needed
                decimal decAmountNeeded = decProductRecipes[i, intProductIndex] * intQuantity;

                // Subtracts ingredients from available inventory
                decIngredientInventories[i] -= decAmountNeeded;
            }
        }
        #endregion



    }
}



