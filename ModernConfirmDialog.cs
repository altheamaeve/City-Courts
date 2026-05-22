using System;
using System.Drawing;
using System.Windows.Forms;

namespace City_Courts
{
    internal sealed class ModernConfirmDialog : Form
    {
        private ModernConfirmDialog(string title, string message, string confirmText, string? cancelText)
        {
            BackColor = Color.FromArgb(246, 248, 243);
            ClientSize = new Size(460, 230);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Color.FromArgb(23, 77, 52)
            };

            Label lblTitle = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0),
                Font = new Font("Bahnschrift SemiBold", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Text = title
            };

            Label lblMessage = new Label
            {
                AutoSize = false,
                Location = new Point(28, 78),
                Size = new Size(404, 78),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.FromArgb(36, 42, 46),
                Text = message
            };

            Button btnConfirm = new Button
            {
                DialogResult = DialogResult.OK,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(242, 118, 33),
                ForeColor = Color.White,
                Font = new Font("Bahnschrift SemiBold", 10F, FontStyle.Bold),
                Location = string.IsNullOrWhiteSpace(cancelText) ? new Point(324, 174) : new Point(316, 174),
                Size = new Size(108, 38),
                Text = confirmText
            };

            btnConfirm.FlatAppearance.BorderSize = 0;

            header.Controls.Add(lblTitle);
            Controls.Add(header);
            Controls.Add(lblMessage);
            Controls.Add(btnConfirm);

            AcceptButton = btnConfirm;

            if (!string.IsNullOrWhiteSpace(cancelText))
            {
                Button btnCancel = new Button
                {
                    DialogResult = DialogResult.Cancel,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(73, 83, 92),
                    Font = new Font("Bahnschrift SemiBold", 10F, FontStyle.Bold),
                    Location = new Point(200, 174),
                    Size = new Size(108, 38),
                    Text = cancelText
                };

                btnCancel.FlatAppearance.BorderColor = Color.FromArgb(209, 216, 205);
                Controls.Add(btnCancel);
                CancelButton = btnCancel;
            }
        }

        public static bool ShowConfirmation(IWin32Window owner, string title, string message, string confirmText = "Confirm", string cancelText = "Cancel")
        {
            using ModernConfirmDialog dialog = new ModernConfirmDialog(title, message, confirmText, cancelText);
            return dialog.ShowDialog(owner) == DialogResult.OK;
        }

        public static void ShowMessage(IWin32Window owner, string title, string message, string buttonText = "OK")
        {
            using ModernConfirmDialog dialog = new ModernConfirmDialog(title, message, buttonText, null);
            dialog.ShowDialog(owner);
        }

        public static bool ShowDeleteConfirmation(IWin32Window owner, string subject)
        {
            using ModernConfirmDialog dialog = new ModernConfirmDialog(
                "Delete Reservation",
                $"You're about to permanently delete {subject}. This action cannot be undone.",
                "Delete",
                "Cancel");

            return dialog.ShowDialog(owner) == DialogResult.OK;
        }

        public static bool ShowCancelReservationConfirmation(IWin32Window owner, string subject)
        {
            using ModernConfirmDialog dialog = new ModernConfirmDialog(
                "Cancel Reservation",
                $"Cancel this reservation?\r\n\r\n{subject}",
                "Cancel",
                "Keep");

            return dialog.ShowDialog(owner) == DialogResult.OK;
        }

        public static bool ShowCancelBookingConfirmation(IWin32Window owner, string subject)
        {
            using ModernConfirmDialog dialog = new ModernConfirmDialog(
                "Cancel Booking",
                $"Cancel this booking?\r\n\r\n{subject}",
                "Cancel",
                "Keep");

            return dialog.ShowDialog(owner) == DialogResult.OK;
        }

        public static bool ShowDeleteCourtConfirmation(IWin32Window owner, string courtName, bool deletesRelatedRecords)
        {
            string details = deletesRelatedRecords
                ? "This will also delete every reservation, event, registration, and photo record connected to this court."
                : "This action cannot be undone.";

            using ModernConfirmDialog dialog = new ModernConfirmDialog(
                "Delete Court",
                $"Delete {courtName}?\r\n\r\n{details}",
                "Delete",
                "Cancel");

            return dialog.ShowDialog(owner) == DialogResult.OK;
        }

        public static bool ShowConversationDeleteConfirmation(IWin32Window owner)
        {
            using ModernConfirmDialog dialog = new ModernConfirmDialog(
                "Delete Conversation",
                "You're about to permanently delete your conversation with the system. This action cannot be undone.",
                "Delete",
                "Cancel");

            return dialog.ShowDialog(owner) == DialogResult.OK;
        }

        public static bool ShowLogoutConfirmation(IWin32Window owner)
        {
            using ModernConfirmDialog dialog = new ModernConfirmDialog(
                "Log Out",
                "Are you sure you want to log out of your account?",
                "Log Out",
                "Cancel");

            return dialog.ShowDialog(owner) == DialogResult.OK;
        }
    }
}
