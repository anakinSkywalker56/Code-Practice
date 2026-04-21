public class Mouse1 extends Mouse{
           //child         //parent
   public Mouse1(int age, String name){
      super(age, name);
   }     
   @Override  
   public void print(){
      super.print(); //print("Andriane 13");
      System.out.println("Angel of God");
   }
  
}