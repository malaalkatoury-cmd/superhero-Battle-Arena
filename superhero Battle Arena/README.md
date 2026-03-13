# Superhero Battle Arena

This is a console-based project written in C#.

## Heroes
The project includes three heroes:
- Warrior: Attacks with a sword and deals strong physical damage.
- Mage: Casts a fireball that deals high magical damage.
- Archer: Shoots arrows from a distance.

## Features
- Abstract class BaseHero
- Inheritance for hero types
- Encapsulation using properties
- Polymorphism with overridden Attack() methods
- Method overloading with Heal()
- Array used to store heroes

## Battle Logic
Each hero introduces themselves, performs an attack, and can heal using two methods:
- Heal() which restores 20 HP
- Heal(int amount) which restores a custom amount 