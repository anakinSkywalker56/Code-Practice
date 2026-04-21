import java.util.*;
import java.awt.event.*;
import javax.swing.*;
import java.awt.*;
import javax.sound.sampled.*;
import java.io.*;


public class Login extends JFrame implements ActionListener
{ 
   JButton logBtn = new JButton("Login");
   JButton regBtn = new JButton("Register");
   JButton exitBtn = new JButton("Exit");
   JPanel bkPanel;
   JTextField textField, textRField;
   JPasswordField passField, passRField;
   JButton loginButton, registerButton, goBackToOptions, goRegBackToOptions;
   ArrayList<String> userDb = new ArrayList<>();
   ArrayList<String> passDb = new ArrayList<>();
   int usersNum = 0;
   CardLayout cardLayout = new CardLayout();
   JPanel menuPanel = new JPanel(cardLayout);
   Clip clip;

   public Login() 
   {
      setSize(1000, 600);
      setTitle("APATO: An Apartment Management System");
      setLocationRelativeTo(null);
      setResizable(false);
      setDefaultCloseOperation(JFrame.DISPOSE_ON_CLOSE);
      setLayout(new GridLayout(1, 2));
      setCursor(new Cursor(Cursor.HAND_CURSOR));
      
  
      bkPanel = new JPanel() {
         ImageIcon apatoBk = new ImageIcon("ApatoBk.jpg");       
         @Override
         protected void paintComponent(Graphics g) {
            g.drawImage(apatoBk.getImage(), 0, 0, getWidth(), getHeight(), this);
         }
      };
      
      JLabel welcomeTitle = new JLabel("Welcome!");
      welcomeTitle.setBounds(60, 70, 400, 100);
      welcomeTitle.setFont(new Font(null, Font.BOLD, 80));
      
      logBtn.setFocusable(false);
      logBtn.setBackground(Color.decode("#127737"));
      logBtn.setForeground(Color.WHITE);
      regBtn.setFocusable(false);
      regBtn.setBackground(Color.decode("#127737"));
      regBtn.setForeground(Color.WHITE);
      exitBtn.setFocusable(false);
      exitBtn.setBackground(Color.decode("#127737"));
      exitBtn.setForeground(Color.WHITE);
     
      logBtn.setBounds(150, 200, 200, 50);
      regBtn.setBounds(150, 270, 200, 50);
      exitBtn.setBounds(150, 340, 200, 50); 
       
      JPanel optionsPanel = new JPanel();
      optionsPanel.setLayout(null);
      
      optionsPanel.add(welcomeTitle);
      optionsPanel.add(logBtn);
      optionsPanel.add(regBtn);
      optionsPanel.add(exitBtn);
      
      JPanel loginPanel = new JPanel();
      loginPanel.setLayout(null);
      
      JLabel loginHeader = new JLabel("Login"); 
     
      JLabel userLabel = new JLabel("Username");
      textField = new JTextField();
      JLabel passLabel = new JLabel("Password");
      passField = new JPasswordField();
      loginButton = new JButton("Login");
      goBackToOptions = new JButton("Go Back");
      
                 
      loginHeader.setBounds(142, 70, 400, 100);
      loginHeader.setFont(new Font(null, Font.BOLD, 80));
      userLabel.setBounds(75, 200, 350, 50);
      userLabel.setFont(new Font(null, Font.PLAIN, 17));
      textField.setBounds(75, 240, 350, 50);
      passLabel.setBounds(75, 290, 350, 50);
      passLabel.setFont(new Font(null, Font.PLAIN, 17)); 
      passField.setBounds(75, 330, 350, 50);
      goBackToOptions.setBounds(150, 395, 90, 40);
      loginButton.setBounds(259, 395, 90, 40);
            
      loginPanel.add(loginHeader);
      loginPanel.add(userLabel);
      loginPanel.add(textField);
      loginPanel.add(passLabel);
      loginPanel.add(passField);
      loginPanel.add(goBackToOptions);
      loginPanel.add(loginButton);
      
      JPanel registerPanel = new JPanel();
      registerPanel.setLayout(null);
      
      JLabel registerHeader = new JLabel("Register");
      JLabel userRLabel = new JLabel("Username");
      textRField = new JTextField();
      JLabel passRLabel = new JLabel("Password");
      passRField = new JPasswordField();
      goRegBackToOptions = new JButton("Go Back");
      registerButton = new JButton("Register");
      
      registerHeader.setBounds(89, 70, 400, 100);
      registerHeader.setFont(new Font(null, Font.BOLD, 80));
      userRLabel.setBounds(75, 200, 350, 50);
      userRLabel.setFont(new Font(null, Font.PLAIN, 17));
      textRField.setBounds(75, 240, 350, 50);
      passRLabel.setBounds(75, 290, 350, 50);
      passRLabel.setFont(new Font(null, Font.PLAIN, 17)); 
      passRField.setBounds(75, 330, 350, 50);
      goRegBackToOptions.setBounds(150, 395, 90, 40);
      registerButton.setBounds(259, 395, 90, 40);
      
      registerPanel.add(registerHeader);
      registerPanel.add(userRLabel);
      registerPanel.add(textRField);
      registerPanel.add(passRLabel);
      registerPanel.add(passRField);
      registerPanel.add(goRegBackToOptions);
      registerPanel.add(registerButton);
     
      menuPanel.add(optionsPanel, "Options");
      menuPanel.add(loginPanel, "Login");
      menuPanel.add(registerPanel, "Register");
      
      logBtn.addActionListener(e -> cardLayout.show(menuPanel, "Login"));
      regBtn.addActionListener(e -> cardLayout.show(menuPanel, "Register"));
      exitBtn.addActionListener(e -> System.exit(0));
      goBackToOptions.addActionListener(e -> cardLayout.show(menuPanel, "Options"));
      goRegBackToOptions.addActionListener(e -> cardLayout.show(menuPanel, "Options"));
      
      
      loginButton.addActionListener(this);
      registerButton.addActionListener(this);
  
      add(bkPanel);
      add(menuPanel);     
      
      setVisible(true);
      
   }
   
   @Override
   public void actionPerformed(ActionEvent e)
   {
      if(e.getSource() == loginButton)
      {  
         if(usersNum == 0)
         {
            JOptionPane.showMessageDialog(null, "Invalid Credentials!", "Invalid", JOptionPane.ERROR_MESSAGE);
         }
         else{
         for(int i = 0; i <= usersNum; i++)
         {
            if(textField.getText().equals(userDb.get(i)) && passField.getText().equals(passDb.get(i)))
            {
               JOptionPane.showMessageDialog(null, "Login Successful!", "Successful", JOptionPane.INFORMATION_MESSAGE);
               textField.setText("");
               passField.setText("");
            }
            else
            {
               JOptionPane.showMessageDialog(null, "Invalid Credentials!", "Invalid", JOptionPane.ERROR_MESSAGE);
            }
         }
         }
      }
      
      try{
            
      if(e.getSource() == registerButton)
      {
         if(textRField.getText().trim().isEmpty() || passRField.getText().trim().isEmpty()){
            JOptionPane.showMessageDialog(null, "Fields Cannot Be Empty!", "Invalid", JOptionPane.ERROR_MESSAGE);
         }
         else{
         userDb.add(textRField.getText());
         passDb.add(passRField.getText());
            JOptionPane.showMessageDialog(null, "Registration Successful!", "Successful", JOptionPane.INFORMATION_MESSAGE);
            usersNum++;
            textRField.setText("");
            passRField.setText("");
         }
      }
      
      } catch(NumberFormatException nfe) {
         JOptionPane.showMessageDialog(null, "Invalid username", "Invalid", JOptionPane.ERROR_MESSAGE);
      }
      
      if((e.getSource() == goBackToOptions) || (e.getSource() == goRegBackToOptions)){
            textField.setText("");
            passField.setText("");

      }
      
   }
}