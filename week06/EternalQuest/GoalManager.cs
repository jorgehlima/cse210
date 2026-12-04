using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    // Member variables
    private List<Goal> _goals;
    private int _score;

    // Constructor
    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    // Start the application
    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            Console.WriteLine();

            DisplayPlayerInfo();

            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            choice = Console.ReadLine() ?? "6";

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;

                case "2":
                    ListGoalDetails();
                    break;

                case "3":
                    SaveGoals();
                    break;

                case "4":
                    LoadGoals();
                    break;

                case "5":
                    RecordEvent();
                    break;

                case "6":
                    Console.WriteLine("Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    // Display the user's current score
    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
    }

    // Display the names of the goals
    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
    }

    // Display the details of the goals
    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }

        Console.WriteLine("The goals are:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    // Create a new goal
    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");

        string goalType = Console.ReadLine() ?? "";

        // Validate the goal type
        if (goalType != "1" && goalType != "2" && goalType != "3")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        // Collect common goal information
        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine() ?? "";

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine() ?? "";

        Console.Write("What is the amount of points associated with this goal? ");

        if (!int.TryParse(Console.ReadLine(), out int points) || points <= 0)
        {
            Console.WriteLine("Please enter a positive number of points.");
            return;
        }

        // Validate name and description
        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(description) ||
            name.Contains(",") ||
            description.Contains(","))
        {
            Console.WriteLine("Names and descriptions must not be empty or contain commas.");
            return;
        }

        // Create the selected goal type
        switch (goalType)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                break;

            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                break;

            case "3":
                Console.Write("How many times does this goal need to be accomplished? ");

                if (!int.TryParse(Console.ReadLine(), out int target) || target <= 0)
                {
                    Console.WriteLine("Please enter a positive target.");
                    return;
                }

                Console.Write("What is the bonus for accomplishing it that many times? ");

                if (!int.TryParse(Console.ReadLine(), out int bonus) || bonus < 0)
                {
                    Console.WriteLine("Please enter a valid bonus.");
                    return;
                }

                _goals.Add(new ChecklistGoal(
                    name, description, points, target, bonus));

                break;
        }

        Console.WriteLine("Goal created successfully!");
    }

    // Record a goal accomplishment
    public void RecordEvent()
    {
        // Check whether goals exist
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }

        // Display the available goals
        ListGoalNames();

        Console.Write("Which goal did you accomplish? ");

        // Validate the user's selection
        if (!int.TryParse(Console.ReadLine(), out int choice) ||
            choice < 1 ||
            choice > _goals.Count)
        {
            Console.WriteLine("Invalid goal selection.");
            return;
        }

        // Retrieve the selected goal
        Goal selectedGoal = _goals[choice - 1];

        // Prevent duplicate accomplishments
        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("This goal has already been completed.");
            return;
        }

        // Record the accomplishment
        int earnedPoints = selectedGoal.RecordEvent();

        // Update the user's score
        _score += earnedPoints;

        // Display the results
        Console.WriteLine(
            $"Congratulations! You have earned {earnedPoints} points!");

        Console.WriteLine(
            $"You now have {_score} points.");
    }

    // Save goals and score to a file
    public void SaveGoals()
    {
        // Ask the user for the filename
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine() ?? "";

        // Validate the filename
        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Please enter a valid filename.");
            return;
        }

        try
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                // Save the player's current score
                outputFile.WriteLine(_score);

                // Save each goal
                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(
                        goal.GetStringRepresentation());
                }
            }

            Console.WriteLine("Goals saved successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving goals: {ex.Message}");
        }
    }

    // Load goals and score from a file
    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine() ?? "";

        // Validate the filename
        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Please enter a valid filename.");
            return;
        }

        // Verify that the file exists
        if (!File.Exists(filename))
        {
            Console.WriteLine("The specified file does not exist.");
            return;
        }

        try
        {
            // Read all lines from the saved file
            string[] lines = File.ReadAllLines(filename);

            // Verify that the file contains information
            if (lines.Length == 0)
            {
                Console.WriteLine("The goal file is empty.");
                return;
            }

            // Extract and validate the saved score
            if (!int.TryParse(lines[0], out int loadedScore) ||
                loadedScore < 0)
            {
                Console.WriteLine("The saved score is invalid.");
                return;
            }

            // Temp store reconstructed goals
            List<Goal> loadedGoals = new List<Goal>();

            // Process each saved goal record
            for (int i = 1; i < lines.Length; i++)
            {
                // Separate the goal type from its attributes
                string[] parts = lines[i].Split(':', 2);

                // Validate the goal record format
                if (parts.Length != 2)
                {
                    Console.WriteLine(
                        $"Invalid goal record on line {i + 1}.");
                    return;
                }

                // Extract the goal type
                string goalType = parts[0];

                // Separate the individual goal attributes
                string[] goalData = parts[1].Split(',');

                // Identify the goal type
                switch (goalType)
                {
                    case "SimpleGoal":
                    {
                        // Validate the SimpleGoal attributes
                        if (goalData.Length != 4 ||
                            string.IsNullOrWhiteSpace(goalData[0]) ||
                            string.IsNullOrWhiteSpace(goalData[1]) ||
                            !int.TryParse(goalData[2], out int points) ||
                            points <= 0 ||
                            !bool.TryParse(goalData[3], out bool isComplete))
                        {
                            Console.WriteLine(
                                $"Invalid SimpleGoal data on line {i + 1}.");
                            return;
                        }

                        // Extract the saved attributes
                        string name = goalData[0];
                        string description = goalData[1];

                        // Reconstruct the SimpleGoal object
                        SimpleGoal simpleGoal = new SimpleGoal(
                            name, description, points, isComplete);

                        // Add the reconstructed object to the temporary list
                        loadedGoals.Add(simpleGoal);

                        break;
                    }

                    case "EternalGoal":
                    {
                        // Validate the EternalGoal attributes
                        if (goalData.Length != 3 ||
                            string.IsNullOrWhiteSpace(goalData[0]) ||
                            string.IsNullOrWhiteSpace(goalData[1]) ||
                            !int.TryParse(goalData[2], out int points) ||
                            points <= 0)
                        {
                            Console.WriteLine(
                                $"Invalid EternalGoal data on line {i + 1}.");
                            return;
                        }

                        // Extract the saved attributes
                        string name = goalData[0];
                        string description = goalData[1];

                        // Reconstruct the EternalGoal object
                        EternalGoal eternalGoal = new EternalGoal(
                            name, description, points);

                        // Add the reconstructed object to the temporary list
                        loadedGoals.Add(eternalGoal);

                        break;
                    }

                    case "ChecklistGoal":
                    {
                        // Validate the ChecklistGoal attributes
                        if (goalData.Length != 6 ||
                            string.IsNullOrWhiteSpace(goalData[0]) ||
                            string.IsNullOrWhiteSpace(goalData[1]) ||
                            !int.TryParse(goalData[2], out int points) ||
                            points <= 0 ||
                            !int.TryParse(goalData[3], out int bonus) ||
                            bonus < 0 ||
                            !int.TryParse(goalData[4], out int target) ||
                            target <= 0 ||
                            !int.TryParse(goalData[5], out int amountCompleted) ||
                            amountCompleted < 0 ||
                            amountCompleted > target)
                        {
                            Console.WriteLine(
                                $"Invalid ChecklistGoal data on line {i + 1}.");
                            return;
                        }

                        // Extract the saved attributes
                        string name = goalData[0];
                        string description = goalData[1];

                        // Reconstruct the ChecklistGoal object
                        ChecklistGoal checklistGoal = new ChecklistGoal(
                            name, description, points, target, bonus,
                            amountCompleted);

                        // Add the reconstructed object to the temporary list
                        loadedGoals.Add(checklistGoal);

                        break;
                    }

                    default:
                        Console.WriteLine($"Unknown goal type: {goalType}");
                        return;
                }
            }

            // Restore the player's goals and score
            _goals = loadedGoals;
            _score = loadedScore;

            // Confirm successful loading
            Console.WriteLine("Goals loaded successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading goals: {ex.Message}");
        }
    }
}