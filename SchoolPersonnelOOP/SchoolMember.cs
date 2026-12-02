public abstract class SchoolMember(string memberName, int memberId)

{

    private string name = "Mr. Cruz";

    private int idNumber = 2045;

    

    public string Name

    {

        get { return name; }

        set { name = value; }

    }


    public int IdNumber

    {

        get { return idNumber; }

        set

        {

            if (value > 0)

                idNumber = value;

            else

                idNumber = 1000; // Default fallback if an invalid ID is entered

        }

    }
}