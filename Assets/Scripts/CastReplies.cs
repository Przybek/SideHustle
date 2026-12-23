// What people say back when you react to their story: re.kind to sympathy, re.joke to a cheeky remark, re.cash when you only hear money.
public static partial class People {
    const string Replies=@"
@drunk
re.kind: You're a good one. I say that to everybody, but I'm pointing this time.
re.kind: Don't be nice to me, I'll cry, and I've only got the one sleeve.
re.kind: That's beautiful. Say it again slower, so I can hold on to it.
re.joke: HA! I'm going to tell that one as mine. I'm going to tell it wrong.
re.joke: You're funny. Both of you.
re.joke: I'd laugh, but if I open up, things come out.
re.cash: Money? I had money. It's in a jar. The jar's in a lake.
re.cash: You can't put a price on it. I tried. Nobody bid.
@stoner
re.kind: Whoa. Thanks. That went all the way in.
re.kind: See, this is what they should teach. This. Whatever this is.
re.kind: You've got a really soft voice for a person with elbows.
re.joke: Heh. Hehehe. Wait. Heh. No, wait, it's still going.
re.joke: I get it. I don't get it. I get it.
re.joke: That's funny now, but it's going to be HUGE at about four.
re.cash: Money's just paper that people agreed to be stressed about, man.
re.cash: I sold something once. I miss it. I don't remember what it was.
@boss
re.kind: Sympathy noted. My assistant will send you a mug.
re.kind: I don't have feelings in this quarter. But thank you.
re.kind: Careful. The last person who was nice to me is in charge of Ohio now.
re.joke: I laughed at something in 2009. It cost me a merger.
re.joke: Very good. Never do that in a meeting.
re.cash: NOW we're talking. You buy it cheap, you say a nice word about it, you sell it. That's the whole university.
re.cash: That's the first sensible question today. Always ask it. Ask it at weddings.
re.cash: Rule one: never fall in love with inventory. Rule two: I've married twice, so rule one.
@nut
re.kind: That's exactly what they'd train you to say. You're very good. Thank you.
re.kind: You believe me? Write that down. No. Don't write anything down.
re.joke: Laugh. Laugh! That's how they count us.
re.joke: That's not a joke, that's page four. How do you know about page four?
re.joke: Good, keep it light, there's a pigeon.
re.cash: Follow the money. I did. It went into a building and never came out.
re.cash: Cash has a stripe in it. Ask yourself what the stripe is FOR.
@bored
re.kind: Oh. That was almost a moment.
re.kind: Thanks. I felt that. It's over now.
re.kind: You're the nicest thing since the vending machine gave me two.
re.joke: I smiled. You couldn't see it. It was on the inside, near the back.
re.joke: That's going to last me till lunch. It's three o'clock.
re.cash: They pay me by the hour. I've noticed every single one.
re.cash: If I had money, I'd be bored somewhere with a pool.
@fisher
re.kind: Kind word on a cold day. The sea never gave me one.
re.kind: You'd have done well aboard. You'd have been sick, but liked.
re.joke: Hah! Had a mate who joked like that. We miss him. He's in Florida.
re.joke: A gull told me that one. It was better from the gull.
re.joke: You've a mouth like a bait bucket. I mean it warmly.
re.cash: There's money in fish. It's getting the fish to hand it over.
re.cash: A pike pays for a week. A moonjaw pays for the boat you lost catching it.
@busker
re.kind: That's going in the second verse. You'll be 'stranger'. It rhymes with danger, so watch yourself.
re.kind: Applause! One person, but I heard it in stereo.
re.joke: Badum tss. See, I'd have the cymbal, but the cymbal's in the pawn shop.
re.joke: You're a natural. Terrible timing, wonderful face.
re.joke: I'll trade you that joke for a chorus.
re.cash: The secret is to stop playing until they pay. I made nine dollars.
re.cash: I tried selling out. Nobody came to the sale.
@honest
re.kind: Thank you. You meant about two thirds of that, and it's plenty.
re.kind: That helped a little. I'd tell you if it hadn't.
re.kind: I like the way you say things. The things themselves were average.
re.joke: That was a joke. I saw it. I'm glad for you.
re.joke: It's not funny, but you worked hard on it.
re.cash: You could make money with that. Not much, and people would know.
re.cash: I'm paid what I'm worth. We looked at it together and were both quiet.
@gossip
re.kind: Aww. I'm going to tell EVERYONE you said that.
re.kind: You're sweet. That's not what I heard, but you're sweet.
re.joke: Oh that's GOOD. Who's it about? It's about somebody. Blink if it's the banker.
re.joke: Stop it, I'll have to repeat that, and I've got a list already.
re.joke: You're wicked. Walk with me. No, slower, there's people.
re.cash: You want to know who has money? The ones with the bad shoes. Always.
re.cash: I could sell what I know. But then who'd I tell?
@gym
re.kind: That's a warm-up for the HEART, champ.
re.kind: Bring it in. No? Okay. Air hug. Feel the lats.
re.kind: Kindness is a muscle, and brother, you are SHREDDED.
re.joke: HA! That was twelve abs. I counted.
re.joke: Good set! Two more jokes, then rest.
re.cash: Only currency I need is protein. And money, for the protein.
re.cash: You want to get rich? Lift something heavy and carry it to somebody who'll pay. That's reps AND revenue.
@granny
re.kind: Oh, you dear thing. Come here. You've something on your face. It's your face. Lovely.
re.kind: I'll put you in the will. It's mostly spoons.
re.kind: My late husband never said anything so nice. He mostly said 'Move'.
re.joke: Cheeky. I like that. I've buried cheekier.
re.joke: Oh, hush. I'm eighty-one, I'll crack something.
re.cash: Money? I keep it in the freezer, dear. Under the peas. I've said too much.
re.cash: Save half, spend half, and hit anybody who asks about the third half.
@excop
re.kind: Don't. I've got a system, and that's not in it.
re.kind: Noted. In the good column. There's room, it's a short column.
re.joke: You think that's funny? Because it was. Don't tell anyone.
re.joke: Humor. That's usually the first sign.
re.cash: People who ask about money have a reason. I'm going to look at you for a while.
re.cash: Pension's bad. View's good. I can see six doors from here.
re.cash: Fair question. Same one I'd ask the suspect.
@romantic
re.kind: You see? SOMEBODY understands. Everyone said there was no one, and there you were, by a hydrant.
re.kind: That's the loveliest thing anybody's said to me since about ten.
re.kind: Careful with words like that. I've proposed over less.
re.joke: You hide behind jokes. I hide behind curtains. We're the same.
re.joke: I laughed, and then I sighed. That's called a full lunch.
re.cash: Love doesn't cost a thing. Flowers are nine dollars.
re.cash: I'd give it all up for one dance. It's fourteen dollars. That's all of it.
@dog
re.kind: {dog} likes you. {dog} doesn't like anyone. {dog} bit a priest.
re.kind: You're a good boy. Person. Sorry. Habit.
re.kind: See, dogs know. {dog} leaned on you. That's a contract.
re.joke: {dog}'s laughing. That's the laugh. It looks like panting, but it's got irony in it.
re.joke: I told {dog} that one. It went better.
re.cash: I don't have money. I have {dog}. {dog} ate the money.
re.cash: You could get rich walking dogs. You'd smell, but rich.
@gambler
re.kind: That's a sign. You being nice is a SIGN. What's your shoe size? I'm playing it.
re.kind: You're lucky, I can feel it. Can I rub your sleeve?
re.joke: Ha! Double or nothing, do another one.
re.joke: I had five dollars on you not being funny. Worth it.
re.joke: That's the best joke I've heard all day, and I bet against you.
re.cash: I don't lose money. I lend it to Tuesday.
re.cash: Ask me when the wheel stops. It's still going. It's been going since March.
@tourist
re.kind: You're so friendly! The guidebook said to expect shouting.
re.kind: Can I take a picture of you being nice? Do it again. Slightly left.
re.joke: Oh, is that the local humor? It's on page twelve! It says to laugh. Ha ha!
re.joke: I'm telling that at home. I'll need to explain hydrants first.
re.cash: Everything costs so little here! I bought a fan. I bought three. We don't have electricity at the cottage.
re.cash: I paid forty dollars for a parking space. I came by train.
@normal
re.kind: Thanks. I needed that more than I expected.
re.kind: That's decent of you. Most people just nod and look at the bus.
re.joke: Ha. All right, that was pretty good.
re.joke: I'm going to think of a comeback on the way home, and it'll be perfect.
re.joke: My {kin} tells jokes like that. We only invite them at Christmas.
re.cash: You and me both. If you hear of something, I'm in.
re.cash: Honestly? I'd settle for the car starting.
@night
re.kind: You're very calm for this hour. Whatever hour it is.
re.kind: Thank you. It's quieter in here now. I mean my head. Mostly.
re.kind: Nobody's kind after midnight unless they mean it. Or before it, really.
re.joke: Shh. Funny, but shh. The street's asleep.
re.joke: I'll laugh at that tomorrow. It takes a while to arrive.
re.cash: Night rate's better. It's the same money, but nobody's looking at it.
re.cash: Sleep's free. That's how you know there's a catch.
";
}
