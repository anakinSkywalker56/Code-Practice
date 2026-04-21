import java.util.*;

public class Array{
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
      
      int[][] arr = new int[2][5];
      
            
      int choice = 0;
      do{
         System.out.println("Welcome to array test, enter an option\n[1] POPULATE\n[2] PRINT\n[3] DISPLAY ODD\n[4] DISPLAY EVEN\n[5] EXIT");
         choice = sc.nextInt();
         
         switch(choice){
            case 1:
               // POPULATE
               System.out.println("POPULATE");
               for(int i=0; i<2; i++){
                  for(int j=0; j<5; j++){
                     System.out.printf("Content [%d][%d]", i,j);
                     arr[i][j] = sc.nextInt();
                  }
               }
               break;
            case 2:
               //PRINT
               System.out.println("\n\nPRINT");
               for(int i=0; i<2; i++){
                  for(int j=0; j<5; j++){
                     System.out.print(arr[i][j] + " ");
                  }
                  System.out.println();
               }
               break;
            case 3:
               //DISPLAY ODD
               System.out.println("\n\nDISPLAY ODD");
               for(int i=0; i<2; i++){
                  for(int j=0; j<5; j++){
                    
                     if(arr[i][j]%2 == 1){
                        System.out.print(arr[i][j] + " ");
                     }
                  }
               }
               break;
            case 4:
               //DISPLAY EVEN
               System.out.println("\n\nDISPLAY EVEN");
               for(int i=0; i<2; i++){
                  for(int j=0; j<5; j++){
                    
                     if(arr[i][j]%2 == 0){
                        System.out.print(arr[i][j] + " ");
                     }
                  }
               }
               break;
            
         }
      }while(choice != 5);
   }
}