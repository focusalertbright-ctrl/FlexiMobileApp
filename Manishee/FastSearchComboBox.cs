using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manishee
{
    public class FastSearchComboBox
    {
        private readonly ComboBox _comboBox;
        private readonly string _tableName;
        private CancellationTokenSource _cts;

        ICommonFunctions icomon = new CommonFunctionClass();

        public FastSearchComboBox(ComboBox comboBox, string tableName)
        {
            _comboBox = comboBox;
            _tableName = tableName;

            _comboBox.DropDownStyle = ComboBoxStyle.DropDown;
            _comboBox.AutoCompleteMode = AutoCompleteMode.None; // We manage drop down manually for speed

            _comboBox.TextUpdate += OnTextUpdate;
        }

        private async void OnTextUpdate(object sender, EventArgs e)
        {
            string searchText = _comboBox.Text;
            int selectionStart = _comboBox.SelectionStart;

            // Debounce: Cancel previous pending request if user is typing rapidly
            _cts?.Cancel();
            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            try
            {
                await Task.Delay(300, token); // Wait 300ms after last keystroke

                /*DataTable dt = await icomon.ProductLoadmasterForDgvCmb("flview_productmaster", "ProductSearch", searchText);



                if (token.IsCancellationRequested) return;

                // Update items without clearing user focus
                _comboBox.BeginUpdate();
                _comboBox.DataSource = dt;
                _comboBox.DisplayMember = "Name";
                _comboBox.ValueMember = "mid";
                _comboBox.EndUpdate();

                // Restore cursor placement
                _comboBox.Text = searchText;
                _comboBox.SelectionStart = selectionStart;
                _comboBox.SelectionLength = 0;

                if (!_comboBox.DroppedDown && dt.Rows.Count > 0)
                {
                    _comboBox.DroppedDown = true;
                    Cursor.Current = Cursors.Default;
                }*/
            }
            catch (TaskCanceledException)
            {
                // Swallowed expected cancellation
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}