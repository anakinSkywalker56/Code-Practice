import javax.swing.*;
import java.awt.*;
import java.awt.event.*;

public class Demo extends JFrame{
   public void display(){
      JFrame frame = new JFrame("hi");
      
      JLabel l1 = new JLabel("HI");
      
      l1.setText("hi");
      frame.add(l1);
      frame.setVisible(true);
   }
   public static void main(String[]args){
      Demo d = new Demo();
      d.display();
   }
}