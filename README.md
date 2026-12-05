# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
OKAY so there were so many technical errors I had which was really frustrating but the one that took me the longest to figure out was the kick animation/kickable items not working. I genuinely didn't understand why it wouldn't work at first because I would kick the item, the animation to kick would show, but the item was NOT being kicked at all. It wouldn't move an inch. They way I figured it out was very small steps that led to a solution. Within the KickAttack script, in the OnTriggerEnter2D method, I wrote a debug log that would tell what exactly the code was registering: the item? the collisions? the objects? the planforms the items were on? I felt like it had something to do with the collisions because while I was editing it, I don't know, it seemed like I wasn't aligning it correctly. After like three or four different lines of debug code within the method, it ended up NOT being the collisions but rather something within the KickLeft and KickRight, specifically the KickAttack script. I saw it was a problem with the kick amount the player had on the item. I had to amp it up high in order for it to look like it was being kicked. 


### Milestone 2
I had this one technical error with the game over UI, it would show "Final Score" instead of what the rubric/example had which was the "Common: # Uncommon: #, Rare: #." So I obviously knew it was with the script. I looked at the GameOverUI script and noticed a common factor popping up: _itemstring. I realized that I was using the same _itemString for all the rarity levels so I changed it to include the common, uncommon, rare tex instead. Then I took a look at the Activate() method because the same _itemstring was showing in it. So, I did the same thing: change the _itemstring to the different rarity levels. After I fixed that, the game over UI was fine. Another problem I had that I just need to vent about even though it's not really technical was the scoreboard. OMG it was so tedious to do (but still it was fun to figure out how to fix it). To sum it up, the box behind the text was too big or they weren't aligned correctly with each other and the text so when I adjusted that, all of a sudden, the words were doing the same thing. I had to down size the words and it took a while because I was going through every other pixels. Eventually it worked and it was fine. But then I forgot to change the font to the pixelated font the rest of the game had so I did that but then... I had to re-adjust everyutghing again because the font was just ginormous on everything. I downsized the text itself and then I had to adjust the whole thing AGAIN. It was tedious but still fun. 

## Playtesting Reports
### Milestone 1
#### Report 1
To Harini: I noticed that when you jump, there's no jump animation for it, it's just the idle animation. Also, when you jump, it feels a bit sluggish to me, I don't know what that could be though. But either way, I like how smooth your walking animation is.

#### Report 2
To Nia: I saw you don't have a jumping animation, I don't know if it's because you didn't make one or something went wrong. But I really like your background, it's giving Alice in Wonderland!

### Milestone 2
#### Report 1
To Harini: I played the game and the jump is a bit strange. I dont think you need to worry a lot about it but if you really want, just change it in the player settings. Its gonna be the gravity scale or the jump force. You can mess with the settings a bit and tweak it to your liking. But thats only if you care a lot about the jump. The main bug I saw was the jump animation and kick. When you jump and kick in the air, the kick animation doesnt play. If it does, theres a delay in it. When I was kicking the items and jumping around a lot, it was just in the idle position for most of it. This is probably because theres no transition for jump to kick so the game/code registers first the jumping animation to its completion THEN it'll do the kick, which is why theres a delay in the kicking. 

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
