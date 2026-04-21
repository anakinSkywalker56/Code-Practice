public class Main{
   public static void main(String[]args){
      Inventory inv = new Inventory();
      
      Item item1 = new Item("Hp Potion", 5);
      Item item2 = new Item("Mana Potion", 3);
      Item item3 = new Item("Staff of Metal Mastery", 1);
      
      inv.addItem(item1);
      inv.addItem(item2);
      inv.addItem(item3);
      
      inv.displayItems();
   }
}