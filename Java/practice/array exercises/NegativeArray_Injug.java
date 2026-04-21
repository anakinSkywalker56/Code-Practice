import javax.swing.JOptionPane;

public class NegativeArray_Injug{
   public static void main(String[]args){
      String msg = "";
      int[] test_array;
      
      try {
         String size = JOptionPane.showInputDialog("Enter size: ");
         test_array = new int[Integer.parseInt(size)];
         msg = "Array has a size of " + size;
      } catch (NegativeArraySizeException e) {
         msg = "You entered a negative size for the Array";
      } catch (NumberFormatException e) {
         msg = "You entered a non-numeric size for the Array";
      }
      
      JOptionPane.showMessageDialog(null, msg);
      
      
   }
}