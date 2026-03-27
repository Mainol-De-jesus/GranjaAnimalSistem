using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GranjaAnimalSistem
{
    public class DataGridViewDateTimePickerColumn : DataGridViewColumn
    {

        public DataGridViewDateTimePickerColumn()
       : base(new DataGridViewDateTimePickerCell())
        {
            this.DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        public override DataGridViewCell CellTemplate
        {
            get => base.CellTemplate;
            set
            {
                if (value != null && !value.GetType().IsAssignableFrom(typeof(DataGridViewDateTimePickerCell)))
                    throw new InvalidCastException("Debe ser una celda de tipo DataGridViewDateTimePickerCell");
                base.CellTemplate = value;
            }
        }
    }
}
