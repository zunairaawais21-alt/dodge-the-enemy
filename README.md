# Dodge the Enemy (Space Shooter)

A 2D Windows Forms arcade game built using C# and Object-Oriented Programming (OOP) principles in Visual Studio. The player controls a spaceship to dodge descending enemy ships, manage health, and compete for a high score.

---

## 🎮 Game Mechanics & Rules
* **Objective:** Survive as long as possible while dodging incoming enemy ships.
* **Scoring Points:** Every time an enemy successfully reaches the bottom of the screen without colliding with your ship, you gain **+10 score**.
* **Taking Damage:** If an enemy ship collides with the player, the player loses **-20 health** and drops **-20 score**.
* **Game Over:** The game ends immediately when player health drops to `0`.

## 🛠️ Tech Stack & Architecture
* **Language:** C#
* **Framework:** Windows Forms (WinForms) .NET
* **Design Pattern:** 3-Tier Architecture (Separation of UI, Business Logic, and Data/State management)
* **IDE:** Visual Studio Community

## 📊 Project Documentation
* The structural blueprint of the system can be found in the attached **[UML_Class_Diagram.pdf](./UML_Class_Diagram.pdf)** file, detailing the OOP relationships, inheritance structures, and game loops.

## 🚀 How to Run the Game
1. Clone this repository to your local machine.
2. Open the `.sln` file using Visual Studio Community.
3. Press **Start** (or `F5`) to compile and run the application.
