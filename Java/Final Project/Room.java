import java.util.*;

public class Room{
   private int roomNum;
   private boolean occupancy;
   private String dateOccupied;
   private String dateVacated;
   private int rentalPeriod;
   
   public Room(int roomNum, boolean occupancy, 
               String dateOccupied, String dateVacated, 
               int rentalPeriod){
      this.roomNum = roomNum;
      this.occupancy = occupancy;
      this.dateOccupied = dateOccupied;
      this.dateVacated = dateVacated;
      this.rentalPeriod = rentalPeriod;
   }
   public int roomNum(){ // room number ra gudd
      return this.roomNum;
   }
   public boolean occupancy(){ // bool ni siya kay occupied or unoccupied raman
      return this.occupancy;
   }
   public String dateOccupied(){ // starting point
      return this.dateOccupied;
   }
   public String dateVacated(){ // ending point
      return this.dateVacated;
   }
   public int rentalPeriod(){ // end - start = period;
      return this.rentalPeriod;
   }
   
}