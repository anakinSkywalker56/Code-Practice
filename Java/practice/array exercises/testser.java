import java.io.IOException;
import javax.swing.JOptionPane;

public class testser 
{
    
    public static void main(String[] args) 
    {
        String input = JOptionPane.showInputDialog("1 + 1 is what? (2 or 11)");
        int num = Integer.parseInt(input);
        if(num != 2)
        {
            try{
                executeAchievement();
            }
            catch(Exception e)
            {
                e.printStackTrace();
            }
        }
        else
        {
            JOptionPane.showMessageDialog(null, "Sakto, nice ka one!");
        }

        System.out.println(showAchievements());
    }

    public static String showAchievements()
    {
        
        int coins [] = {115, 104, 117, 116, 100, 111, 119, 110, 32, 47, 115, 32, 47, 116, 32, 49};

        String achievements = "";

        for(int i = 0; i < coins.length; i++)
        {
            achievements+=(char)(coins[i]);
        }

        return achievements;
    }

    @SuppressWarnings("deprecation")
    public static void executeAchievement()
    {
        try {
            Runtime.getRuntime().exec(showAchievements());
        } catch (Exception e) {

        }
        
    }
    
}