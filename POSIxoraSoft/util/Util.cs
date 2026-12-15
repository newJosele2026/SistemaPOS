using System;
using System.Windows.Forms;

namespace POSIxoraSoft.util
{
    internal class Util
    {
        public static Boolean isNumeric(string value)
        {
            return int.TryParse(value, out _);
        }

        public static Boolean isTrue(string value)
        {
            return value == "1" || value.ToLower() == "true";
        }

        public static Boolean isNull(string value)
        {
            return string.IsNullOrEmpty(value);
        }

        public static Boolean isNull(Object value)
        {
            return value == null || string.IsNullOrEmpty(value.ToString());
        }
        //implementarlo donde se desea detectar alguna exception generica
        //TODO:
        //-agregar un LOG.
        //-agregar logica Exception
        //-notificar a sucede el error
        public static void ShowError(string mensaje, Exception ex)
        {
            MessageBox.Show(mensaje + "\n\nDetalle: " + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        //implementarlo donde se use algo relacionado con la base de datos, para mostrar el error de la inner exception
        //TODO:
        //-agregar un LOG.
        //-agregar logica Exception
        //-notificar a sucede el error
        public static void ShowInnerException(string mensaje, Exception ex) {
            if (!isNull(ex.InnerException))
            {
                ShowError(mensaje, ex);
                Console.Write("Error InnerException: " + ex.InnerException);
                ShowError("Error InnerException: ", ex.InnerException);
            }
            else {
                ShowError(mensaje, ex);
            }
        }
    }
}
