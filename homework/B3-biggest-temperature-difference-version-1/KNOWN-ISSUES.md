# Known issues

The program works for correct input. These cases give a wrong answer or a crash:

- After a line with wrong data the settlement number is one too low, because the wrong line is not in the list.
  Input `3 2 30`, `10 11`, `10 x`, `5 30`: prints 2, right is 3.
- The program crashes when every line is wrong.
  Input `2 2 30`, `1 x`, `2 y`: crash, right is a message that there is no valid settlement.
- The program crashes when a line has more numbers than days.
  Input `1 2 30`, `1 2 3`: crash, right is to treat the line as wrong.
