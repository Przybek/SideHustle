// Things people ask for. One at a time per person, in this order. The rules are in Favours.cs.
//   @who | what is needed | what they pay | effects | title on the guide card
//   ask, yes, no: the offer. wait: when you come back with nothing. give: what the player says. done: the thank-you.
//   there: what the other person says when the favour is a message.
public static partial class People {
    const string Asks=@"
@abe | type radio | 165 | mood+ | Find Abe any radio
ask: A man's coming at noon for the radio he pawned. I sold the radio. I need A radio. I don't need THE radio. He's got cataracts.
yes: Any make. If it hums, it's the one he remembers.
no: Then I'll hum at him myself.
wait: Noon came. I told him it's a different noon. Bring me a radio.
give: One radio. It hums.
done: Beautiful. He cried. He said it never sounded so good. Here, and don't tell him it's a different one, he'll want the first one back.

@abe | talk okafor | 95 | mood+ rep | Take Abe's envelope to the bank
ask: Take this envelope to Ms. Okafor at the savings bank. Don't open it. Don't shake it. If it ticks, that's a watch.
yes: Good. If she smiles, leave. She doesn't smile.
no: Smart. I wouldn't carry it either. I'm not carrying it.
wait: It's across town and you've still got it. I can see it. It's ticking.
there: From Abe? She opens it and counts without moving her lips. He's eleven years late, and it's four dollars over. Tell him I noticed both.
give: She noticed the four dollars.
done: She NOTICED? Oh, that's good. That's as close as we've been since 1994. Here, buy yourself a hat.

@silas | haul 6 | 90 | ammo mood+ | Bring Silas a rabbit
ask: Stew's got everything but the stew. Get me a rabbit. A stupid one. The smart ones taste of worry.
yes: Walk slow. They hear knees.
no: Then it's bark again.
wait: That's not a rabbit. That's you, holding nothing.
give: Here's your rabbit.
done: Good ears on it. Those go in first. Take these rounds, I found them in the last pot.

@silas | coffee | 70 | mood+ smokes | Bring Silas a real coffee
ask: Haven't had a proper coffee since the bridge was one lane. The machine kind. In the cup with the holes in it. Bring me one.
yes: Don't drink any. I'll know. I'll know from the level.
no: Forget I spoke. The trees will.
wait: I can smell that you walked past one.
give: Careful, it's hot.
done: He holds it for a long time. That's terrible, he says. That's exactly how I remember it.

@ranger | talk silas | 80 | mood+ rep | Ask Silas what he's doing out there
ask: Could you ask Silas, very casually, whether he's hunting? I'd ask him myself, but he offers me soup and then I forget.
yes: Casually! Like you're asking about the weather! But with animals in it!
no: That's okay! I'll leave him another leaflet!
wait: Did you ask? Did he offer you the soup? Did you eat the soup?
there: Hunting? He looks at the pot. He looks at the ears on the table. Birdwatching, he says. Tell them I'm birdwatching. Some of the birds were very slow.
give: He says he's birdwatching.
done: Oh, that's WONDERFUL. I'll bring him a bird book! Here, this is from the outreach budget. You're the first outreach.

@marge | haul 13 | 130 | mood+ | Bring Marge a catfish
ask: A man told me there's no catfish left in this water. He told me loudly. Bring me one. I'm going to put it on his windshield.
yes: Bigger is better. It's a big windshield.
no: Fine. I'll write him a note. It won't smell the same.
wait: His car's still clean. I look at it every day.
give: One catfish. It's furious.
done: Look at that face. It even looks like him. This is above the market price, because it isn't for the market.

@ray | talk june | 65 | mood+ rep | Ask June about the peaches
ask: Go to June. Buy nothing. Just ask her, with your eyes, what's in the peaches.
yes: With the EYES. Then come back and tell me with your mouth.
no: You're scared of the answer. So am I. That's why I sent you.
wait: You've been standing near peaches. I can tell. What did she say?
there: He sent you, didn't he. She cuts a peach in half and shows you both halves. Peach, she says. Tell him it's peach. He won't like it.
give: She says it's peach.
done: PEACH. That's exactly what it would be. He writes it down and underlines it until the pen goes through. You've earned this.

@june | type fan | 135 | mood+ | Find June a fan
ask: The cherries are sweating. I'd like a fan. It isn't for me. I sweat a normal amount.
yes: Thank you. It doesn't need to be pretty. The cherries aren't, either.
no: That's honest. I'll blow on them.
wait: No fan yet. The cherries have started to apologize.
give: One fan, slightly bent.
done: It's bent, it's loud, and it works. I've married worse. Take this, it's what a fan costs, plus what the cherries would have.

@mo | coffee | 55 | mood+ smokes | Bring Mo a coffee
ask: Fella on nights fell asleep in a crate, and we shipped him. He's in Lisbon. He loves it. Bring me a coffee before I end up in Lisbon.
yes: Black. Like the water. Not THIS water.
no: Then wave when the boat goes.
wait: I closed one eye. Just the one. It's in Lisbon already.
give: Coffee. Stay in the country.
done: That'll do it. I can hear my hair. Here, off the books, and the books are wet anyway.

@val | parts 2 | 260 | mood+ | Bring Val two repair parts
ask: I've got a wagon on the lift and it's been there so long there's a bird in it. I need two repair parts. The bird needs the wagon gone, or maybe it doesn't.
yes: Keller has them. Say they're for you. We're not talking, me and Keller.
no: No problem. The bird's got seniority.
wait: Still two short. The bird's got eggs now. This is becoming a building.
give: Two parts, as ordered.
done: Perfect. Wagon's done, the bird kept the hood. This covers the parts, the trip and not telling Keller.

@leon | type guitar | 340 | mood++ | Find Leon a guitar to smash
ask: I need a guitar to smash on stage. Not mine! Are you crazy? One with a face you'd WANT to smash.
yes: The uglier the better. If it's pretty, I'll write it a song, and we're back where we started.
no: Then I'll smash a chair again. Nobody gets the chair.
wait: The show's coming and I've got nothing to break except my voice.
give: This one's got it coming.
done: Oh no. It's lovely. Listen to that. I can't smash that. I'm keeping it. I'll smash the drummer's. Here, best money I ever spent on not doing something.

@esme | talk wendell | 90 | mood++ | Take Esme's note to the motel
ask: Would you take this to Wendell at the motel? It's a recipe. It's for a cake. It's not a recipe, dear, but it does have cake in it.
yes: If he blushes, look at the curtains. They're nice curtains.
no: You're right. I'm seventy-four. I'll do it myself. In a year or two.
wait: Did you give it to him? What did he do with his hands?
there: He reads it once standing up and once sitting down. Two eggs, he whispers. She put two EGGS. He asks if you've ever been in love, and then says not to answer.
give: He sat down for it.
done: He sat DOWN. Oh. Oh my. She fans herself with a tea towel. This was my cab fare, but I believe I'll walk.

@dee | coffee | 45 | mood++ | Bring Dee a coffee
ask: If I fall asleep standing up, technically I'm still open. Get me a coffee. Our machine only makes a sound.
yes: Cool. I'll be here. That's not a promise, that's just how it is.
no: Fair. I wouldn't either.
wait: Is that coffee? No. That's your hand.
give: Coffee, for the technically open.
done: I felt something. In my face. I think that's joy, or the cup's leaking. Take this from the penny tray. It's not all pennies.

@marco | cans 2 | 75 | mood+ part | Get Marco two energy drinks
ask: I'm two reps from my best ever and I'm EMPTY. I need two cans. The energy ones. The ones that taste like a battery's birthday.
yes: YES. That's the attitude. Carry one in each hand. Even it out.
no: That's okay! I'll lift the feeling!
wait: I've been holding the bar since you left. It's fine. I can't feel it. Any cans?
give: Two cans. Don't mix them.
done: He drinks both at the same time. Something in his neck says thank you. Take a part, it fell off when I lifted the shelf.

@okafor | type case | 175 | mood+ rep | Find Ms. Okafor a case
ask: I require a case. My last one was taken by a man with a very convincing face. I'd like one with a lock, or a reputation.
yes: Thank you. I'll note that you said yes. I note everything.
no: Noted.
wait: You said yes on a weekday, and now it's now. A case, please.
give: One case. It has a reputation.
done: She opens it, closes it, opens it. There's a sandwich in here. She takes the sandwich out with two fingers and pays you in new bills, in order.

@wendell | type tv | 240 | mood+ | Find Wendell a TV for room six
ask: Room six has been looking at a drawing of a television for nine days. They've been very kind about it. I need a real one.
yes: You're a wonderful person. Room six said to say so. I'm saying it early.
no: I'll draw them a second channel.
wait: They've started writing their own shows in there. It's good. It's sad. Please hurry.
give: One television. Three dimensions.
done: You can hear them clapping through the wall. That's it. That's why I do this. That, and I live here.

@vinnie | talk leon | 75 | mood+ | Tell Leon he owes Vinnie a record
ask: Tell Leon he owes me a record. Or an apology. Or a record of an apology. I'd stock that.
yes: Say it in a minor key.
no: You're a B-side, you know that?
wait: Has he heard it? Was there a pause? With Leon you've got to listen to the pause.
there: Vinnie said that? He plays one chord and lets it die. Tell him that was it. That was the apology. It's never been recorded, so he can't sell it.
give: He played one chord. That was it.
done: What chord? E minor? He gave me an E MINOR? He turns away for a second and does something to a shelf. We're good. We're good. Take this.

@hank | haul 11 | 70 | mood+ | Bring Hank a perch for Colonel
ask: Colonel only eats perch. Fresh. I gave him tinned once, and he moved in with a neighbor for a week. Get me a perch.
yes: He says thanks. That's him, thanking. It's the ear.
no: He heard that. He's going to need a minute.
wait: No perch? Don't look at me. Look at HIM. You tell him.
give: One perch, for Colonel.
done: Look at that. Tail's going. He took it behind the paint. He does his accounts there. Here, that's from both of us.

@ines | more moves 1 | 190 | mood+ | Win Ines's bet: finish a moving job
ask: I've got money down that says you can't finish a moving job. Whole thing, door to door. Prove me wrong, and I'll pay you out of what I lose. I've thought about it. It works.
yes: Ha! It's in the Work app. I'll be over here, betting on the stairs.
no: That's what I said you'd say. I just made ten dollars.
wait: Tick, tick. I've got a second bet on whether you'll ask me for a hint.
give: Moved it. All of it.
done: ALL of it? Including the thing with the legs? Unbelievable. I lost two hundred and I won three. Never tell anyone how.

@alma | talk abe | 85 | mood+ cigars | Ask Abe about Alma's ring
ask: I pawned a ring with Abe in 1971. Go and ask him if it was real. I told my husband it was. He's been dead for years, but he's still asking.
yes: You're a dear. Watch his left eyebrow. The right one lies.
no: Quite right. Let the dead wonder.
wait: What did he say? What did the eyebrow say?
there: Alma's ring? He puts both hands on the counter. It was glass. I gave her the price of a diamond and I never sold it. The left eyebrow doesn't move at all. Tell her it was real.
give: He says it was real.
done: She looks at you for a while. It was glass, dear, she says. I bought it myself, at a fair. So that's what he does with his money. Take some cigars. Take the good ones.

@curtis | type camera | 310 | mood+ ammo | Find Curtis a camera
ask: Somebody goes through my bins at night. I want it on film. Get me a camera. Any camera. Don't point it at me.
yes: Good. Pay cash. Leave through a different door from the one you came in.
no: Interesting. He looks at your shoes. Same size as the prints.
wait: Bins were done again last night. Neatly. That's what bothers me. Camera.
give: One camera, pointed at nobody.
done: He sets it up right there and watches the first night in fast forward. That's me, he says. That's my robe. He's quiet. We don't talk about this. He counts out the bills without looking down.

@fern | bag | 95 | mood++ papers | Bring Fern a bag of your own
ask: I sell the seeds, right, but nobody ever brings me back the plant. It's like being a teacher. Could I try one of yours? One bag.
yes: Aw. No rush. It grows how it grows. Then you bag it, though.
no: That's cool. The seeds and I will just imagine it.
wait: Is it growing? Are you talking to it? Not about work, I hope.
give: One bag. I grew it myself.
done: Oh. OH. That's little Harbor. Look at you, all grown up. I'm not crying, it's the fertilizer. Take the money. Take papers. Take a leaflet about soil.

@odette | talk june | 110 | mood+ rep | Ask June what she wants for her jacket
ask: The woman at the fruit stand is wearing a jacket I made in 1998. She doesn't know. Ask her what she wants for it. Do not say my name. Do not say 'vintage'.
yes: Good. Stand up straight when you ask. You're asking for me.
no: Then I will watch it walk past again. Every day. With juice on it.
wait: Well? Did she let go of it? Is there more juice?
there: This? She looks at the sleeve. It was two dollars at the church. It's the only thing I own that fits. I wouldn't sell it, but whoever made it knew exactly where an elbow goes.
give: She won't sell. It fits her.
done: She turns to the mirror and fixes a pin that was already straight. Leave it with her, she says. That's what it's for. Then she pays you anyway, and too much.

@lou | more flips 1 | 380 | mood+ | Sell Big Lou one restored car
ask: I've got a big sign, a big lot and a big smile, and none of these cars start. Fix me ONE. Sell me one car that goes forward, and there's a bonus in it on top.
yes: That's the spirit! Get a wreck from the yard, four repairs, and bring it here. Wave when you drive in. It looks good to people passing.
no: No? Then I've got a car for you. It's red. That's all I can legally say.
wait: I pushed one into the sun today, so it'd look busy. Where's my car?
give: You bought it. It goes forward.
done: It goes FORWARD! He takes a lap around the lot with the window down, yelling his own name. Here's the bonus. Backward was going to be extra.
";
}
