# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
OKAY so there were so many technical errors I had which was really frustrating but the one that took me the longest to figure out was the kick animation/kickable items not working. I genuinely didn't understand why it wouldn't work at first because I would kick the item, the animation to kick would show, but the item was NOT being kicked at all. It wouldn't move an inch. They way I figured it out was very small steps that led to a solution. Within the KickAttack script, in the OnTriggerEnter2D method, I wrote a debug log that would tell what exactly the code was registering: the item? the collisions? the objects? the planforms the items were on? I felt like it had something to do with the collisions because while I was editing it, I don't know, it seemed like I wasn't aligning it correctly. After like three or four different lines of debug code within the method, it ended up NOT being the collisions but rather something within the KickLeft and KickRight, specifically the KickAttack script. I saw it was a problem with the kick amount the player had on the item. I had to amp it up high in order for it to look like it was being kicked. 


### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
To Harini: I noticed that when you jump, there's no jump animation for it, it's just the idle animation. Also, when you jump, it feels a bit sluggish to me, I don't know what that could be though. But either way, I like how smooth your walking animation is.

#### Report 2
To Nia: I saw you don't have a jumping animation, I don't know if it's because you didn't make one or something went wrong. But I really like your background, it's giving Alice in Wonderland!

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
