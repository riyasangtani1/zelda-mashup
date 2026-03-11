# ScientificallyTheBest

Link to backlog: https://scientifically-the-best.atlassian.net/jira/software/projects/SBT/boards/1/backlog



As of right now (Feb 19), there are no known major bugs in our design. We all ensured we did not have any bugs by reviewing each other's codes and discussing troublesome points during our Sprint Review meetings. Some tools that we are using that are not explicitly required include the Jira platform. In the beginning of the sprint, we created a backlog on all the tasks that must be completed by the end of the sprint. During our first sprint review meeting, we assigned stories based on the number of subtasks the story takes to be completed. As the sprint went on, we marked which stories were To Do, In Progress, or Done a we went along and this was a great way of measuring what work still needs to be done. This platform also allowed us to check on the requirments of our individual tasks. Our program runs a video game in which a player can move in any direction, become damaged, and attack. The user can also toggle through various blocks, enemies, and items. The user is also able to reset and/or quit the game. We also have a program that can read JSON files that we made for our sprints and turn them into visual graphics. All required functionality is present. 


QUICK SUMMARY:

We have moved away from making the legend of zelda into making a game mash up where princess peach has turned
evil and is trying to destroy the gaming metaverse. Your goal is to stop her and her clones from doing so as
you use aspects from various retro games.
Main things we have implemented and/or improved upon this sprint:
    - Item usage
    - Rooms and Room Design
    - Doors between Rooms
    - Pause menu
    - Enemy Count

CONTROLS:
 
 Gameplay: 
 Movement
    WASD / ARROW KEYS   - 4 Directional Movement
    Z/N                 - ATTACK
 Items
    1 - Use Selected Item
 etc
    Q   - QUIT
    R   - RESET
 Mouse
    Left Click - Go to next room 
    Right Click - Go to previous room
 Pause
    Esc - Pause Game
    
Pause Screen:
 Item Selection
    WASD / ARROW KEYS   - Swap selection
    Enter               - Confirm Selection
 etc
    Q   - QUIT
 Pause
    Esc - Resume Game
 

BUGS/BEHAVIOR:
    - Certain controls do not take priority, if you are holding a direction to walk, and try to attack, the attack wont go through
    - Animation for walking does not start on pressing a direction, rapidly pressing right will make it look like link is sliding across the map 
    - Currently the level design has not been finalized
    - Our pause menu takes two presses of escape to pause on game restart / first time you open it
    - Sometimes when you go through a door it takes you to the wrong room
    - No level background has been added
    - Our movement has no velocity yet
    
    
