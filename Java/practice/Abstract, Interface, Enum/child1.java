public class child1 extends Parent{
   
   public child1(int base, int height){
    super(base,height);  
   }
   
   @Override
   public void area(){
    int ans = getBase() * getHeight();
   System.out.printf("The area of the rectangle is: ", ans); 
     
   }
}