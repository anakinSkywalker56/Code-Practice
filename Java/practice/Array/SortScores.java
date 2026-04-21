import java.util.*;

public class SortScores{
   private String students;
   private String answers;
   
   public SortScores(String students, String answers){
      this.students = students;
      this.answers = answers;
   }
   
   public String getStudents(){
      return this.students;
   }
   public String getAnswers(){
      return this.answers;
   }
   
   public void scan(){
      Scanner sc = new Scanner(System.in);
      
      System.out.print("Enter number of students: ");
      int sn = sc.nextInt();
      
      String[] names = new String[sn];
      int[] score = new int[sn];
      int count = 0;
      
      for(int i=0; i<sn; i++){
         System.out.print("Enter name: ");
         names[i] = sc.next();
         System.out.print("Enter student's answer: ");
         this.answers = sc.next(); 
         
         String key = "FTTFTFTTFF";
         
         for(int j=0; j<key.length(); j++){
            if(getAnswers().charAt(j) == key.charAt(j)){
               count++;
            }
         }
         score[i] = count;
         count = 0;
      }
      
      display(names, score, sn);
   }
   
   public void display(String[] names, int[] score, int sn){
      System.out.println("\n\n------CLASS RECORD------");
      for(int i=0; i < sn; i++){
         for(int j=0; j < sn-1; j++){
            if(score[j] < score[j+1]){
               int temp1 = score[j];
               score[j] = score[j+1];
               score[j+1] = temp1;
               
               String temp2 = names[j];
               names[j] = names[j+1];
               names[j+1] = temp2;
            }
         }
         System.out.printf("%d. %s - %s\n", i+1, names[i], score[i]);
      }
   }
}