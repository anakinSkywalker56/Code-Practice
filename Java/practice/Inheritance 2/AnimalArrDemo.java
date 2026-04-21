class Gay {
   @Override
   public String toString() {
       return "Penis sucker";
   } 
}  

public class AnimalArrDemo{
   public static void main(String[]args){
      Animal[] animalRef = new Animal[3];
      animalRef[0] = new Dog();
      animalRef[1] = new Cat();
      animalRef[2] = new Mouse();
      
      for(int x=0; x<animalRef.length; x++){
         animalRef[x].speak();
      }
      
      Gay g = new Gay();
      
      System.out.println(g.toString());
   }
};