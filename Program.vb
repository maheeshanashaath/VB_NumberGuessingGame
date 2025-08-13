Module NumberGuessingGame
    Sub Main()
        Dim rand As New Random()
        Dim numberToGuess As Integer = rand.Next(1, 101) ' Random number between 1-100
        Dim userGuess As Integer = 0
        Dim attempts As Integer = 0

        Console.WriteLine("Welcome to the Number Guessing Game!")
        Console.WriteLine("Guess a number between 1 and 100:")

        While userGuess <> numberToGuess
            Console.Write("Enter your guess: ")
            Dim input As String = Console.ReadLine()

            If Integer.TryParse(input, userGuess) Then
                attempts += 1

                If userGuess < numberToGuess Then
                    Console.WriteLine("Too low! Try again.")
                ElseIf userGuess > numberToGuess Then
                    Console.WriteLine("Too high! Try again.")
                Else
                    Console.WriteLine($"Congratulations! You guessed the number in {attempts} attempts.")
                End If
            Else
                Console.WriteLine("Invalid input. Please enter a number.")
            End If
        End While

        Console.WriteLine("Press any key to exit...")
        Console.ReadKey()
    End Sub
End Module
