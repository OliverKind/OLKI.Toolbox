/*
 * OLKI.Toolbox.Widgets
 * 
 * Initial Author: Oliver Kind - 2021
 * License:        LGPL
 * 
 * Desctiption:
 * An extended ComboBox that supports multi search and auto drop down width. Only works if DropDownStyle is DropDownList.
 * 
 * 
 * This program is free software; you can redistribute it and/or modify
 * it under the terms of the LGPL General Public License as published by
 * the Free Software Foundation; either version 3 of the License, or
 * (at your option) any later version.
 * 
 * This program is distributed WITHOUT ANY WARRANTY; without even the implied
 * warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * LGPL General Public License for more details.
 * 
 * You should have received a copy of the GNU General Public License
 * along with this program; if not check the GitHub-Repository.
 * 
 * */

using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace OLKI.Toolbox.Widgets
{
    /// <summary>
    /// An extended ComboBox that supports multi search and auto drop down width. Only works if DropDownStyle is DropDownList.
    /// </summary>
    public class ExtComboBox : ComboBox
    {
        #region Fields
        /// <summary>
        /// Search text
        /// </summary>
        private string _searchText = "";

        /// <summary>
        /// Time of last key press
        /// </summary>
        private DateTime _lastKeyTime = DateTime.MinValue;
        #endregion

        #region Properties
        /// <summary>
        /// Get or set wait time, to add char to multi search Text. 0 for no multi search. Only works if DropDownStyle is DropDownList.
        /// </summary>
        [Category("Extendet")]
        [DefaultValue(500)]
        [DisplayName("Multi Search Time")]
        [Description("Wait time, to add char to multi search Text. 0 for no multi search. Only works if DropDownStyle is DropDownList.")]
        public int MultiSearchTimeout { get; set; } = 500;
        #endregion

        #region Methods 
        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            if (this.DropDownStyle != ComboBoxStyle.DropDownList)
            {
                base.OnKeyPress(e);
                return;
            }

            // Only consider normal characters
            if (char.IsControl(e.KeyChar)) return;

            // After Search Timeout, start a new search
            if (this.MultiSearchTimeout == 0 || (DateTime.Now - this._lastKeyTime).TotalMilliseconds > this.MultiSearchTimeout) _searchText = "";

            this._lastKeyTime = DateTime.Now;
            this._searchText += e.KeyChar;

            //Select the matching item
            int MatchIndex = this.FindString(this._searchText);
            if (MatchIndex >= 0)
            {
                this.SelectedIndex = MatchIndex;
            }
            else
            {
                // If no match found, reset search text and try again
                this._searchText = e.KeyChar.ToString();
                MatchIndex = this.FindString(this._searchText);
                if (MatchIndex >= 0) this.SelectedIndex = MatchIndex;
            }

            // Prevent standard processing of the ComboBox
            e.Handled = true;
            base.OnKeyPress(e);
        }

        /// <summary>
        /// Set the selected intex of the ComboBox to the first Index, if the ComboBox has Items
        /// </summary>
        public void SetToFirstIndex()
        {
            Tools.ComboBox.SetToFirstIndex(this);
        }

        /// <summary>
        /// Set the selected intex of the ComboBox to the defined Index, if the ComboBox has the Index
        /// </summary>
        /// <param name="index">Index to set</param>
        public void SetToIndex(int index)
        {
            Tools.ComboBox.SetToIndex(this, index);
        }

        /// <summary>
        /// Set the selected intex of the ComboBox to the lst Item, if the ComboBox has Items
        /// </summary>
        public void SetToLastIndex()
        {
            Tools.ComboBox.SetToLastIndex(this);
        }

        /// <summary>
        /// Calculates the optimal DropDownWidth of the ComboBox to show the full drop down text an avoid cotting it of, because it is loonger than the DropDownWidth
        /// </summary>
        public void SetAutoDropDownWidth()
        {
            Tools.ComboBox.AutoDropDownWidth(this);
        }
        #endregion
    }
}