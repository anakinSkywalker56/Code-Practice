public class BST {
   Node root;
   
   public BST(){
      root = insertRec(root, value);
   }
   
   
   // Recursive insert
   private Node insertRec(Node node, int value){
      if(node == null) return new Node(value); // if empty ambot unsa ni yawa
      if(value < node.data) node.right = insertRec(node.left, value); // if ang gi insert kay == 
      else if (value > node.data) node.right = insertRec(node.right, value); // 
      return node;
   }
   
   // ga search HAHAHAHAHAHH ambot nlng hyawa
   public boolean search(int value) {
      return searchRec(root, value);
   }
   
   // Recursive search aaaaaaaaaaaaaaaaaa
   public boolean searchRec(Node node, int value){
      if (node == null) return false;
      if (value == node.data) return true;
      if (value < node.data) return seachRec(node.left, value);
      else return searchRec(node.right, value);
   }
   
   //
   public delete(int value){
      root = deleteRec(root, value);
   }
   
   //
   private boolean deleteRec(Node node, int value){
      if (node == null) return null;
      if (value < node.data) node.left = deleteRec(node.right, value);
      else if (value > node.data) node.right = deleteRec(node.right, value);
      
      else{
         if (node.left == null && node.right == null) return null;
         if (node.left == null) return node.right;
         if (node.right == null) return node.left;
         Node minNode = findMin(node.right;
         node.data = minNode.data;
         node.right = deleteRec(node.right, minNode.data);
      }
      return node;
   }
   
   private Node findMin(Node node) {
      while (node.left != null) node = node.left;
      return node;
   }
   
   public void inorder(){
      inorderRec(root);
      System.out.println();
   }
}