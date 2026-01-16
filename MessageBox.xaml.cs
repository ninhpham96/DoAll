using System.Windows;
using System.Windows.Media;
using System.Windows.Input; // Để dùng Key.Escape

namespace TestFluentValidation
{
    public enum MessageType
    {
        Info,
        Success,
        Warning,
        Error,
        Confirmation
    }

    public partial class MessageBox : Window
    {
        public MessageBox()
        {
            InitializeComponent();
        }

        // CẬP NHẬT: Thêm 2 tham số strOk và strCancel (mặc định là null)
        public static bool? Show(string message,
                                 string title,
                                 MessageType type = MessageType.Info,
                                 string? strOk = null,
                                 string? strCancel = null)
        {
            MessageBox msg = new MessageBox();
            msg.txtMessage.Text = message;
            msg.txtTitle.Text = title;

            // Gọi hàm Setup kèm theo text của nút
            msg.SetupType(type, strOk, strCancel);

            return msg.ShowDialog();
        }

        private void SetupType(MessageType type, string? strOk, string? strCancel)
        {
            switch (type)
            {
                case MessageType.Info:
                    SetIcon("M11,9H13V7H11M11,20H13V11H11V20Z", Brushes.LightBlue);
                    // Nếu người dùng không truyền text vào (null) thì dùng mặc định là "OK"
                    btnOk.Content = !string.IsNullOrEmpty(strOk) ? strOk : "OK";
                    btnCancel.Visibility = Visibility.Collapsed;
                    break;

                case MessageType.Success:
                    SetIcon("M9,16.17L4.83,12L3.41,13.41L9,19L21,7L19.59,5.59L9,16.17Z", new SolidColorBrush(Color.FromRgb(76, 175, 80)));
                    btnOk.Content = !string.IsNullOrEmpty(strOk) ? strOk : "OK";
                    btnCancel.Visibility = Visibility.Collapsed;
                    break;

                case MessageType.Warning:
                    SetIcon("M13,14H11V9H13M13,18H11V16H13M1,21H23L12,2L1,21Z", new SolidColorBrush(Color.FromRgb(255, 152, 0)));
                    btnOk.Content = !string.IsNullOrEmpty(strOk) ? strOk : "OK";
                    btnCancel.Visibility = Visibility.Collapsed;
                    break;

                case MessageType.Error:
                    SetIcon("M19,6.41L17.59,5L12,10.59L6.41,5L5,6.41L10.59,12L5,17.59L6.41,19L12,13.41L17.59,19L19,17.59L13.41,12L19,6.41Z", new SolidColorBrush(Color.FromRgb(244, 67, 54)));
                    btnOk.Content = !string.IsNullOrEmpty(strOk) ? strOk : "OK";
                    btnCancel.Visibility = Visibility.Collapsed;
                    break;

                case MessageType.Confirmation:
                    SetIcon("M12,2C17.5,2 22,6.5 22,12C22,17.5 17.5,22 12,22C6.5,22 2,17.5 2,12C2,6.5 6.5,2 12,2M11,19H13V17H11M12,15C13.5,15 14.7,14 15,12.7C15.2,11.8 14.8,11 14.2,10.5C13.6,10 13,9.5 13,8.5H11C11,9.8 12.2,10.5 12.8,11C13.2,11.3 13.4,11.7 13.3,12.1C13.2,12.5 12.8,12.8 12.3,12.9C11.5,13.1 11,13.6 11,15", new SolidColorBrush(Color.FromRgb(33, 150, 243)));

                    // Logic Confirmation: Cần cả nút OK và Cancel
                    // Nếu null thì mặc định là "Yes" và "No"
                    btnOk.Content = !string.IsNullOrEmpty(strOk) ? strOk : "Yes";
                    btnCancel.Content = !string.IsNullOrEmpty(strCancel) ? strCancel : "No";

                    btnCancel.Visibility = Visibility.Visible;
                    break;
            }
        }

        private void SetIcon(string pathData, Brush background)
        {
            iconPath.Data = Geometry.Parse(pathData);
            iconBorder.Background = background;
        }

        // Xử lý phím ESC để đóng cửa sổ
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Key == Key.Escape)
            {
                this.DialogResult = false;
                this.Close();
            }
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed) DragMove();
        }

        private void btnOk_Click(object sender, RoutedEventArgs e) { DialogResult = true; Close(); }
        private void btnCancel_Click(object sender, RoutedEventArgs e) { DialogResult = false; Close(); }
        private void btnClose_Click(object sender, RoutedEventArgs e) { DialogResult = false; Close(); }
    }
}