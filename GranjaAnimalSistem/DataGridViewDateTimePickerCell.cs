using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GranjaAnimalSistem
{
    public class DataGridViewDateTimePickerCell : DataGridViewTextBoxCell
    {
        public DataGridViewDateTimePickerCell() : base()
        {
            this.Style.Format = "dd/MM/yyyy";
        }

        public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
        {
            base.InitializeEditingControl(rowIndex, initialFormattedValue, dataGridViewCellStyle);

            var ctl = DataGridView.EditingControl as DataGridViewDateTimePickerEditingControl;

            if (this.Value == null || this.Value == DBNull.Value)
            {
                ctl.Value = DateTime.Today;
            }
            else
            {
                ctl.Value = Convert.ToDateTime(this.Value);
            }
        }

        public override Type EditType => typeof(DataGridViewDateTimePickerEditingControl);

        public override Type ValueType => typeof(DateTime);

        public override object DefaultNewRowValue => DateTime.Today;
    }
}
