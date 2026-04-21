import javax.swing.*;
import java.awt.*;
import java.awt.event.*;

public class DemoTest implements ActionListener{
   JFrame frame = new JFrame("Demo");
   JPanel panel = new JPanel();
   JLabel code = new JLabel("Code");
   JLabel quantity = new JLabel("Quantity");
   JButton button = new JButton("Confirm");
   JLabel amount = new JLabel("Amount");
   
   JTextField codeInput = new JTextField(16);
   JTextField quantityInput = new JTextField(16);
   JTextField amountInput = new JTextField(16);
   
   
   public void displayFrame(){
     frame.setSize(new Dimension(500,500));
     frame.setLocationRelativeTo(null);
     frame.setDefaultCloseOperation(JFrame.EXIT_ON_CLOSE);
     frame.setVisible(true);
     panel.setLayout(null);
     
     code.setBounds(30,30,50,10);
     quantity.setBounds(30,60,50,10);
     amount.setBounds(30,120,50,10);
     
     codeInput.setBounds(150,30,300,20);
     quantityInput.setBounds(150,60,300,20);
     button.setBounds(150,90,300,20);
     amountInput.setBounds(150,120,300,20);
     
     panel.add(code);
     panel.add(codeInput);
     panel.add(quantity);
     panel.add(quantityInput);
     button.addActionListener(this);
     panel.add(button);
     panel.add(amount);
     panel.add(amountInput);
     
     frame.add(panel);
     
   }
   public void actionPerformed(ActionEvent e){
      int foodCode = Integer.parseInt(codeInput.getText());
      double foodQuant = Double.parseDouble(quantityInput.getText());
      double total;
      
      switch(foodCode){
         case 1001:
            total = 10.00 * foodQuant;
            amountInput.setText("" + total);
            break;
         case 1002:
            total = 11.25 * foodQuant;
            amountInput.setText("" + total);
            break;
         case 1003:
            total = 12.50 * foodQuant;
            amountInput.setText("" + total);
            break;
      }
   }
   
   public static void main(String[]args){
      DemoTest d = new DemoTest();
      d.displayFrame();
   }
}