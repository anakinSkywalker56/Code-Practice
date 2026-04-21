import javax.swing.*;
import java.awt.*;
import java.awt.event.*;

public class PaymentFrame extends JFrame implements ActionListener {

    // Variables
    JTextField txtRoomNo = new JTextField(10);
    JTextField txtCashPayment = new JTextField(10);
    JTextField txtPaymentPeriod = new JTextField(10);
    JComboBox<String> cmbPaymentStatus = new JComboBox<>(new String[] { "Paid", "Unpaid", "Overdue" });
    JButton btn = new JButton("Generate Receipt");

    public PaymentFrame() {
        super("Payment");
        setSize(1000, 1000);
        setLayout(new GridLayout(5, 2, 20, 20)); // GridLayout for structured layout
        setBounds(50, 50, 650, 300);
        setDefaultCloseOperation(JFrame.EXIT_ON_CLOSE);
        setLocationRelativeTo(null);

        add(new JLabel("Room No:"));
        add(txtRoomNo);

        add(new JLabel("Cash Payment:"));
        add(txtCashPayment);

        add(new JLabel("Payment Period (Months):"));
        add(txtPaymentPeriod);

        add(new JLabel("Payment Status:"));
        add(cmbPaymentStatus);

        add(btn);
        btn.addActionListener(this);

    }

    @Override
    public void actionPerformed(ActionEvent e) {
        try {
            int roomNo = Integer.parseInt(txtRoomNo.getText());
            int cashPayment = Integer.parseInt(txtCashPayment.getText());
            int paymentPeriod = Integer.parseInt(txtPaymentPeriod.getText());
            String paymentStatus = (String) cmbPaymentStatus.getSelectedItem();

            String receipt = "Receipt:\n" +
                    "-----------------\n" +
                    "Room No: " + roomNo + "\n" +
                    "Cash Payment: " + cashPayment + "\n" +
                    "Payment Period: " + paymentPeriod + " months\n" +
                    "Payment Status: " + paymentStatus + "\n" +
                    "Total Payment: " + (cashPayment * paymentPeriod);

            JOptionPane.showMessageDialog(this, receipt, "Payment Receipt", JOptionPane.INFORMATION_MESSAGE);
        } catch (NumberFormatException ex) {
            JOptionPane.showMessageDialog(this, "Please enter valid numeric values for Room No, Payment, and Period.",
                    "Input Error", JOptionPane.ERROR_MESSAGE);
        }
    }
}