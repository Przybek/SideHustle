// Handwritten people: neighbours, regular customers, the law, the woods, the pawn counter and the yard sellers.
public static partial class People {
    const string Town=@"
@ray 21 | Ray | Hot dog cart | gossip | ~0
hi: There you are. Mustard first, news second, bill third.
hi: Come here, come here. Not so loud. The buns have ears.
hi: You didn't hear it from me, and you'll hear all of it from me.
am: Morning! Sausages are awake, and so is the whole of Pine Street, and let me tell you why.
night: Late customers tip better and tell more. Sit down. There's no chair. Lean.
storm: Rain in the mustard. That's a new flavor. Don't tell June.
dark: Power's out, so everybody's outside talking. Best day of my year.
bear: The bear walked right past my cart. Took nothing. I was insulted.
tired: You look like you slept in a bun. I've done it. The seam gets you.
smoky: You smell like my nephew's car. He's a good boy. He's fifty.
hot: Two officers asked me about you. I gave them one hot dog and the wrong street.
armed: Hey, hey, put that behind the napkins. It's a family cart.
load: Is that from the house with the green door? Because if it is, I know a story.
sore: You knocked me into my own onions. Everyone knows. I told them.
fond: My favorite pair of ears! Extra onions. Don't ask what they cost, it's friendship.
talk: June's been buying peaches by the crate. Nobody needs that many peaches unless something's wrong.
talk: Mo talks to the seagulls. I asked one of them about it. He took a bun and left.
talk: The motel man's writing a book, and I'm in it. I'm the baker. I sell HOT DOGS.
talk: I put a rumor out on Monday about my own cart. By Wednesday I believed it and closed early.
talk: Leon's drummer left him. Over a woman, a van, or a sandwich, depending on who's eating.
talk: They say the mayor dyes his hair. I say what hair.
talk: Every cart has a secret sauce. Mine's ketchup. That's the secret.
talk: Val fixed my wheel for free. That's how it starts. Next thing you know you're naming cars together.
talk: A man ordered with no mustard. I'm not saying he's a criminal. I'm saying I wrote down his plate.
talk: Esme knows something about the garden show. She's been gluing petals on. That's all I'll say. It's tulips.
bye: Come back when you've got something to trade. News, I mean. Or money.
bye: Say nothing to anybody. And tell them I sent you.
tip: Listen. This is worth two hot dogs, but for you, one. {0}
? Who do you think took the 'n' from the Pine Street sign? I have a list.
- June. > I KNEW it. He writes it on a napkin. The napkin goes in the bread drawer with the others. > mood+
- It was me. > He's delighted. He won't tell a soul. By the time you cross the road, a woman you've never met nods at you. > mood+ rep
- The wind. > The wind! He laughs until he has to hold on to the umbrella. That's what they WANT you to say. > 
? Quick, taste this. New sausage. Tell me honestly.
- It's great. > It's yesterday's. But look at your face, you meant it. Have another one, it's from Monday. > mood++
- What's in it? > My lawyer said never to answer that on a weekday. > 
- I've had worse. > That goes on the sign. 'I've had worse.' He's already looking for the chalk. > mood+

@june 22 | June | Fruit stand | honest | ~1
hi: Hello. The peaches are fine, the pears are not, and that apple is decorative.
hi: Good to see you. You look a bit tired and your jacket's on wrong. I say it because nobody else will.
hi: Welcome. I'd sell you a melon, but I've met the melon.
am: Everything's fresh this morning. That's true until about eleven.
night: I'm closing. The strawberries closed on Tuesday.
storm: The roof's leaking on the cherries. I'll be selling them as washed.
collector: That collector offered me fifty for my crate. It's a crate. I told him so. He bought it anyway.
tired: You should sit down. I mean that as criticism.
smoky: You smell of pine and bad planning.
hot: The police asked if you were trouble. I said yes, but polite.
armed: I don't like that. The gun, and also the shoes.
load: That's too heavy for you. It's too heavy for most people. Don't be brave at a fruit stand.
sore: You hit me, and I didn't deserve it. I went through the whole week to check.
fond: I like you. I've thought about it, and there are three reasons.
talk: A lady asked if my oranges were sweet. I said two of them were. We looked for them together.
talk: I tried advertising. I wrote 'Average plums'. We sold out. People are starved for it.
talk: My sister had a baby. She asked if he was beautiful. I said he was very complete.
talk: I returned a dollar to a man once, and he moved to another town.
talk: Leon played me his new song. I told him the quiet part was good. All four seconds.
talk: A peach bruises if you look at it wrong. I respect that in a fruit.
talk: Everyone wants to know what's in season. Onions. It's always onions.
talk: Ray tells people I have a secret. I have a bad knee. I've told everyone.
talk: I was asked to be a judge at the garden show. Once.
bye: Goodbye. I enjoyed most of that.
bye: Take care. You won't, but take care.
tip: I checked this one myself before repeating it. {0}
? Ray's been telling people that I'm hiding something in the peaches. Should I say something?
- Tell him the truth. > I did. He said that's exactly what a person with a secret would say. She sighs and gives you a peach. It's a good one. > mood+
- Hide something in them. > She has never considered it. You can see it happening. Oh dear, she says. Oh, that would be so funny. > mood++
- What's in the peaches? > Peach. And a stone. Then she squints at one. Mostly peach. > 
? My scale is broken in your favor by about a dollar. Would you want to know?
- I'd want to know. > Now you do. You're the first person this week. Here, take the dollar and four more, I'm rounding up decency. > cash5 rep
- I'd rather not. > I understand. I'll have it fixed after you've left, and I'll think about you a little. > mood-
- Keep it broken. > She writes 'broken' on the scale in big letters. Now it's everybody's. > mood+

@mo 23 | Mo | Dock hand | fisher | ~2
hi: Tide's in. So am I. That's about all the news.
hi: Mind the rope. That rope's older than both of us and in a worse mood.
hi: You've got land legs. No shame in it. A bit of shame in it.
am: Been up since four. The fish were up at three. That's how they win.
night: Quiet now. You can hear the boats lying to each other.
storm: That's not a storm. I've seen a storm. That's the sky clearing its throat.
bear: Bears can swim, you know. I've raced one. Lost by a neck. His neck.
crate: Crate went over the side of a truck? In my day the crates went over on purpose.
tired: Sleep on a boat once. You'll never complain again, and you'll never sleep again.
smoky: That fog's coming off you, not the water.
hot: Harbor patrol's looking about. I told them you were a buoy.
armed: You planning to shoot a fish? They take that personally.
load: Bend your knees, breathe out, and swear. In that order.
sore: You put me in the drink, near enough. The sea's done worse. The sea didn't mean it.
fond: Here's my deckhand. Pull up a bucket. That one's got a crab in it, not that one.
talk: I caught a fish so big the photograph weighed six pounds.
talk: Forty years at sea and the only thing that ever bit me was my wife's parrot.
talk: There's a pike out there called Gerald. He owes me a boot.
talk: The gulls know me. We had words in 1988 and we've both kept to them.
talk: I tried living inland. Too still. I fell over every time the house didn't move.
talk: Never whistle on a pier. The wind thinks you're asking for something.
talk: A net's just a lot of holes that agreed on something.
talk: Ray says I talk to seagulls. I don't. I listen, and I nod.
talk: Half a delivery van came in with the tide this morning. The front half's still delivering, I suppose.
bye: Fair winds. And if they're not fair, complain to somebody else.
bye: Off you go. Mind the crab.
tip: Fella on the evening boat told me this, and he's too seasick to lie. {0}
? I'll tell you about the one that got away. Do you want the short one or the true one?
- The true one. > It was four inches long and I dropped it. He looks out to sea. Forty years I've carried that. Thank you. > mood++
- The short one. > Big fish. Bigger liar. He's proud of it. It took him a decade to get it down to four words. > mood+
- I've got a truck waiting. > So did the fish. He won't explain. > 
? Hold this end of the rope for a second.
- Hold it. > He walks off. He walks back eleven minutes later with two coffees. He seems surprised you're still there. Impressed, too. > coffee mood+
- What's on the other end? > That's what I've been trying to find out since March. > mood+
- No chance. > Smart. The last fella's in Portugal. > 

@val 24 | Val | Mechanic | normal | ~3
hi: Hey. Don't lean on that. Or that. You can lean on Doris, she's the blue one.
hi: Hi there. If something falls off, it's not from your car. Probably.
hi: You're just in time to hold a flashlight badly.
am: First car of the day. She's nervous. I can hear it.
night: One more bolt. I said that at six.
storm: Wet brakes, bad tires, everyone in a hurry. This is my harvest season.
meet: Car meet tonight. I'm going for the engines. I'm staying for the parking lot arguments.
tired: You're running rough. When did you last have your eyes closed on purpose?
smoky: Is that you, or is it the head gasket? Don't move. Okay. It's you.
hot: Cops rolled by with a bad belt. I heard it before I saw them. That's your early warning, right there.
armed: Whoa. The most dangerous thing in my shop is supposed to be the jack.
load: You need a hoist. Or a friend. I've got a hoist.
sore: You ran me down like a trash can. I straightened the trash can. I'm still working on me.
fond: Hey, you. I tightened something on your truck last time. Don't ask which thing. It was loose.
talk: Doris hasn't started since spring. I don't push her. She'll tell me when she's ready.
talk: Folks describe a noise and do the noise. I've had a grown man meow at me for ten minutes. It was the fan belt.
talk: I had a normal job once. Desk. The chair had nothing to adjust.
talk: You can fix anything with patience, or a bigger hammer. I've got both, and they take turns.
talk: Somebody paid me in tomatoes last week. Good tomatoes. Terrible rent.
talk: Marco came to borrow a jack, and he did reps with it.
talk: You ever notice that nobody apologizes to a car? I do. Every time. That's why they start.
talk: The bolt that's left over is always the one you'll need. That's not mechanics. That's life.
talk: I dated a pilot. He was always checking the wrong gauges.
bye: Go easy on second gear.
bye: See you. Listen for the noise. There's always a noise.
tip: Guy with a rattling muffler told me this, and it cost him twenty bucks. {0}
? If I got Doris running, would you take her out for a spin? She likes the coast road.
- I'd be honored. > Val goes quiet and pats the hood. The horn beeps, very softly. Neither of you touched it. > mood++
- Does she have brakes? > She has opinions about stopping. > mood+
- I'd sell her for parts. > The hood slams shut on its own. Val doesn't say anything. Doris said it. > mood--
? I've got one of these left over. I don't know what it's from. You want it?
- I'll take it. > Good. It was keeping me up at night. If your truck ever makes a sound like a goose, that's where it goes. > part
- Is it from my truck? > Not anymore. > mood+
- Try Doris. > ...Oh my god. Val runs. > mood++

@leon 25 | Leon | Musician | busker | ~4
hi: Hey, hey. You just walked in on the bridge. It's a quiet bridge.
hi: One, two. One, two. Sorry. I check everything now. How are you, how are you.
hi: Oh good, an audience. That doubles it.
am: I don't do mornings. I'm only standing here because I haven't gone to bed.
night: This is my hour. Me, the streetlight, and a guy yelling 'shut up' in B flat.
storm: Thunder's early. Amateur. You come in on the FOUR.
dark: An acoustic evening. The whole town. Finally.
collector: A collector asked for my guitar. I said it's not for sale. He said good.
tired: You've got tour face. That's not a compliment, but it's a club.
smoky: You smell like the second album.
hot: Police asked me for a description. I hummed you.
armed: Easy, easy. I've been booed with worse, but not much worse.
load: Is that an amp? Tell me it's an amp. It's a fridge. I could mic a fridge.
sore: You dropped me on my good shoulder. That's my tambourine shoulder.
fond: My number one fan! There's no number two. We looked.
talk: I've got a song about you. It's called 'Somebody With A Truck'. It's mostly truck.
talk: We had forty people at the last show. Thirty-eight of them were waiting for a bus.
talk: My first band was called Second Band. It got confusing on posters.
talk: I sold my drums to pay for my guitar strings. Then I sold the guitar.
talk: Vinnie says he taught me three chords. He taught me two, and one of them was his chair.
talk: June says the quiet part's the best. So I wrote an album of it. It's forty minutes. It's very well reviewed by June.
talk: Everybody wants the hit. I haven't got a hit. I've got a graze.
talk: A dog howled along last night, and he had it. He had the note. I've been looking for him since.
talk: Tempo's just walking that got famous.
bye: Thank you, you've been a person.
bye: Good night! It's not night? Good that, then.
tip: I overheard it between songs, when nobody was clapping. {0}
? What rhymes with 'truck'?
- 'Luck'. > He freezes. He looks at his hands. Twenty years, he says. Twenty YEARS. You are now a co-writer. It pays five dollars. > cash5 mood+
- You know what rhymes with it. > My mother comes to these shows, man. > mood+
- 'Van'. > He tries it. He sings it for a while. He's crying a little, but he's committed to it. > mood+
? I need one honest opinion about my stage name. 'Leon'.
- It's strong. > It's just my name. I ran out of money after the logo. > mood+
- Add a number. > Leon Four. LEON FOUR. Where are one to three? Nobody knows! That's the tour poster! > mood++
- It's your name. > Yeah. My mom said that too. In that same voice. > mood-

@esme 26 | Esme | Baker, retired | romantic | ~5
hi: Come closer, sweetheart, I only bite pastry.
hi: Oh, you've got flour-sack eyes today. Tell me who broke your heart, or your alarm clock.
hi: Hello, love. I was just thinking about my third husband. He was lovely. He was a baker too, that was the trouble.
am: The first loaf of the day's for luck. The second's for whoever smiles at me first. That was you.
night: Stars out, ovens off. Dangerous hour for a woman with my memories.
storm: I was kissed in a storm like this. Two storms like this. Two different fellas.
collector: A collector looked at my wedding rings. All four. I said they're not a set, they're a history.
tired: Go to bed, my darling. Nothing good was ever decided with eyes like those.
smoky: You smell like the summer of my second husband.
hot: Those officers had such sad shoulders. I gave them a bun and forgot your name for you.
armed: Put it down, love. You catch more with cinnamon.
load: Such strong arms, and such terrible judgement. I married that. Twice.
sore: You pushed me over. I've been swept off my feet by better.
fond: There's my darling. Bend down so I can fix your collar. There. Now somebody could love you.
talk: Love is like dough. Leave it alone in a warm place, and don't keep poking it.
talk: I've buried nobody, thank God. I just outlasted them. They're all in Florida.
talk: Ray thinks nobody knows he likes June. The pigeons know, sweetheart.
talk: My first husband proposed with a doughnut. I ate the evidence.
talk: I've got a letter from a sailor I never answered. I know it by heart. He spelled 'forever' with three r's.
talk: The motel boy writes such beautiful things about boats. Somebody should tell him about people.
talk: I iced a cake for a divorce last week. We used the same bride. We just turned her round.
talk: You should always dance in the kitchen. The floor's already sticky.
talk: I'm eighty-one, and three men on this street still fix their hair when I go past. One of them has hair.
bye: Go on, then. Break a few hearts for me. Gently, with butter.
bye: Kiss somebody today. Or call your mother. One of the two.
tip: Whispered to me over a cinnamon roll, so it's true. {0}
? Be honest with an old woman. Is there somebody?
- There might be. > She claps flour over both of you. Don't tell me the name. Bring them a bun. Bring them two. Here, for courage. > mood++ coffee
- Just the pickup. > Oh, sweetheart. She holds your hand for a while. Does it at least start when you're cold? > mood+
- That's private. > That's a yes, she tells the oven. > mood+
? My fourth husband wants to come back. He's bringing the dog. What do I do?
- Take the dog. > She laughs like a much younger woman. You and I should've met forty years ago. We'd have robbed something. > mood++
- Hear him out. > You're kind. That's how I got the first three. > mood+
- Change the locks. > I did. He's a locksmith. That was number two. No, four. I'll need to look it up. > 

@dominic 31 | Dominic | Regular | boss | 5371511004780410
hi: You're four minutes late. I bill for four minutes.
hi: There you are. Walk with me. Don't walk with me. Stand near me professionally.
hi: I've got a call in five, so let's circle back to now.
night: I'm still at work. I'm always at work. This is work. Hello.
storm: The rain isn't in my calendar.
tired: You look like the third quarter.
smoky: I see you've been doing quality control.
hot: I counted two uniforms on the way here. I'd like us to have fewer.
armed: Is that a negotiating position?
sore: You put me on the ground in front of a client. He signed. I'm still angry.
fond: My best supplier in any sector. I said that at a board meeting. I had to explain it.
talk: I run a company that sells companies. Nobody's asked what's in the middle.
talk: I bought my son a tie. He's thirty. He asked me what I was trying to say.
talk: I haven't laughed since the merger. I was told it tested badly.
talk: My therapist charges less than I do. I told her so. We worked on that for an hour.
talk: This is the only meeting in my week that ends with everyone happier.
bye: Good talk. I'll have somebody feel something about it.
tip: This isn't insider information if we're outside. {0}
? If you had to sum up our relationship in a slide, what's the headline?
- 'Growth.' > He looks at you like a man looking at a sunrise he owns. You're wasted out here, he says. We're all wasted out here. > mood++ rep
- 'Do not print.' > Correct. That was the test. > mood+
- 'Two guys on a corner.' > He takes off his glasses. That's the most honest slide I've seen in eleven years. He pays for it. > cash5
? I have eleven minutes of free time a week. This is it. What do people do?
- Look at the sea. > He looks at it. What's its margin, he asks, and then, quietly: sorry. Sorry. It's nice. > mood+
- Lie down. > Here? He considers the pavement seriously. He puts it in the calendar for March. > mood+
- Nothing. > For how long? With WHO? > 

@priya 32 | Priya | Regular | nut | 1144712000170402
hi: Were you followed? Don't look. Did you look? You looked.
hi: Say something only you would say. Good. Fine. It's you.
hi: Stand on this side. The pigeons over there are new.
am: The sun came up two minutes early. Nobody's talking about it.
night: At night the traffic lights talk. Watch. Red, green. That's a sentence.
storm: They're testing the big sprinkler again.
dark: Power cut. Sure. SURE. That's what they call it when they change the batteries.
bear: That's not a bear. Look at its shoes.
tired: You haven't slept because they moved the night. I've got a chart.
smoky: Good. It blurs your outline.
hot: Two cars, same mustache. Different days. You tell me.
armed: Finally, somebody who reads the news properly.
sore: You knocked me down. That's what they'd have done. That's EXACTLY what they'd have done.
fond: You're the only one I've got written down in green.
talk: The bank closes at nine. The moon comes out at nine. I'm just putting the two next to each other.
talk: I took my microwave apart. There was a clock in it. Why does it need to know the TIME?
talk: Every seventh person on this street has the same left shoe. I've been counting since April.
talk: My cat faces north. I moved the house. He still faces north.
talk: They say there are twelve shops. Count the doors. There are twelve. That's how confident they are.
bye: Walk normally. No. Not like that. Like the other you.
tip: I decoded this from a parking ticket. {0}
? I'm going to say a word and you say the first thing you think. 'Mailbox.'
- 'Hungry.' > She writes it down, underlines it twice, and shows you the page. It already said 'hungry'. She'd written it this morning. > mood++
- 'Letters.' > That's what the mailbox would say. > mood-
- 'Mailbox.' > Oh, you're good. You're very, very good. Who trained you? > mood+
? Take this foil. Put it in your left pocket. Not the right. Never the right.
- Take it. > Good. There's a chewing gum in there as well. That part's just because I like you. > mood++
- What does it block? > She leans in. Tuesdays, she whispers. > mood+
- I'm good, thanks. > That's what the last one said, and now he works at the bank. > 

@kit 33 | Kit | Regular | stoner | 0310900031113420
hi: Heyyy. I've been here for an hour. Or I just got here. One of the two feels right.
hi: Oh, it's you. I was talking to somebody who looked just like you. It was a bin.
hi: You ever stand on a corner and it's just, like... the whole corner?
am: Morning's a lot. There's so much of it at the front.
night: Is it night, or did I put my hood up? Both. Nice.
storm: The rain's falling, but it's also, like, arriving.
tired: You look how I feel, and I feel amazing, so that's confusing for both of us.
smoky: Ahhh. We're in the same room right now. And we're outside.
hot: There was a siren, and I sang the other half. It drove off.
armed: Whoa. That's a very pointy conversation.
sore: You bumped me down last time. The ground's really cold, man. I made friends with it, but still.
fond: Best human. Top five. The other four are dogs.
talk: I bought a clock with no hands. It's always right if you don't push it.
talk: If you put a sandwich in another sandwich, that's a book.
talk: I called my own phone and I was busy. Good for me, you know?
talk: Pigeons walk like they've got a secret and it's in their neck.
talk: I lost a sock in 2019 and yesterday I met a guy wearing it. It suited him.
bye: Later, or earlier, whichever you're going to.
tip: I heard it, or I read it on soup. {0}
? Okay, okay. Would you rather have hands for feet, or a really small horse?
- Small horse. > He nods for almost a minute. His name's Kevin, he says at last. You didn't ask whose. > mood++
- Hands for feet. > But then your shoes are gloves, and gloves are... he has to sit down. He's gone for a while. > mood+
- Neither. > Man. You had two gifts in front of you. > 
? I made a list of what I need from life. I lost it. What do you think was on it?
- Snacks. > It WAS snacks. How did you get my list? He gives you one of the snacks. It's a joint. > joint
- Peace. > Yeah. And snacks, though. > mood+
- A job. > He laughs so gently that you feel bad for having one. > 

@marlon 34 | Marlon | Regular | gym | 5473120306d01000
hi: Quick, spot me. I'm about to lift my expectations.
hi: Yo! You're skipping legs. I can tell from how you stand near things.
hi: Bring it in. Not a hug. A chest bump. Okay, a hug.
am: Up at four, bro. Wasn't on purpose. The shake was still in me.
night: Night's for recovery. And for this. Mostly for this.
storm: Rain's free resistance.
tired: You're overtraining. Or under. I only know the two.
smoky: My coach says this ruins the lungs. My coach is me.
hot: I outran one cop. He wasn't chasing me. I felt bad and went back to say hi.
armed: Bro, that's not how you build shoulders.
sore: You floored me with zero form. That's what hurts.
fond: My favorite cardio's walking over here.
talk: I eat six meals a day. Four of them are the same chicken.
talk: I flexed for my driving license photo. Now I've got to flex every time they stop me.
talk: My grandma can plank for nine minutes. She's watching TV. She forgets she's doing it.
talk: I put my name on the big dumbbell. Somebody else is lifting it. It's fine. It's FINE.
talk: I cried at a yoga class. The teacher said that's a release. I said that's a pec.
bye: Stay hydrated, stay humble, stay massive.
tip: Dude at the squat rack swore on his knees. {0}
? Guess my bench. Go on. Everyone guesses low.
- Four hundred. > He doesn't answer. He just holds your shoulder and looks into the distance like a man on a coin. > mood++
- Is it wood? > It's... is it... he's going to have to check now. > mood+
- I don't care. > That's the healthiest thing anyone's ever said to me. I hate it. > mood-
? Loser does twenty push-ups. I call the coin. Ten bucks on top.
- Flip it. > He flips it very hard. It comes back eventually. > bet10
- I'll just do the push-ups. > You do three. He counts them as twenty. That's friendship. > mood+
- My back's bad. > Everybody's back is bad, bro. That's why we have FRONTS. > 

@bea 35 | Bea | Regular | granny | 3055461100500613
hi: Hello, pet. It's for my knees. Everything's for my knees.
hi: There you are. I brought you a sandwich. Eat it where I can see you.
hi: Don't rush, dear, I told the church group I'm at the dentist.
am: I've been up since five. At my age that's a lie-in.
night: I climbed out of the window, love. It's a bungalow, but I still enjoy it.
storm: Put a hat on. I'm serious. Business can wait, and so can pneumonia.
tired: Straight to bed after this, young man, or young lady, or whichever you prefer.
smoky: Is that the one with the lemon? Mm. Lovely year.
hot: Those nice officers helped me across the road. I'd just come from there.
armed: Put that away before somebody loses a lamp.
sore: You knocked over an old woman. I'd call your mother if I didn't like you.
fond: My good one. I've crocheted you something. It's a hat, or it's a bowl.
talk: My book club hasn't read a book since you started coming.
talk: The doctor asked if I take anything. I said compliments.
talk: My grandson thinks he's hiding it. I've been replacing his with oregano for a year. Mine's the good stuff.
talk: Bingo's got very slow lately, and everybody's having a wonderful time.
talk: I put it in the shortbread once. The vicar did the whole service sitting down.
bye: Mind the curb. And write to me. I know you won't.
tip: Doris from bingo had it from the pharmacist. {0}
? Would you say hello to my niece, dear? She's single, and she's got all her own furniture.
- I'd love to. > She has a photograph ready. It's laminated. She has more than one. > mood++
- I'm on the road a lot. > That's what my Harold said. He was a bus driver. On the 14. > mood+
- What furniture? > Ooh, she says. You ARE serious. She gives you a biscuit and a very long look. > mood+
? They think it's for my knees, you know. Should I tell the girls the truth?
- They already know. > She thinks about bingo for a second. Oh my Lord, she says. Even the vicar. > mood++
- Never. > Quite right. A lady should have one secret and one good handbag. > mood+
- What's wrong with your knees? > Nothing, dear. I can do the splits. > mood+

@tomasz 36 | Tomasz | Regular | honest | 2321120250350510
hi: Good day. I want two things. First is this. Second is to be left alone after.
hi: You are here. Good. I don't like small talk. How's your mother.
hi: I counted money at home. It's correct. Count also. I would.
am: Seven hours I worked already. Now is breakfast.
night: In the night it's quiet, and nobody asks me how to fix their sink.
storm: This isn't rain. At home this is called 'dry'.
tired: Go sleep. You look like wall before paint.
smoky: You are testing own product. My uncle did also this. With vodka. In factory of vodka.
hot: Police asked what I'm doing. I said standing. They wrote it down.
armed: For this you don't need gun. For this you need bag.
sore: You hit me down. I got up. I built four walls that day. One of them, I was thinking about you.
fond: You are okay. I don't say this. Two people I said it to. One is my wife.
talk: I built half of the houses on Oak Street. The good half.
talk: American door, you can open with shoulder. At home, door opens you.
talk: My wife says I never say what I feel. I feel fine. Now I said it.
talk: Everybody here asks 'how are you' and walks away. In first year I followed them to answer.
talk: One man told me 'measure twice'. I measure once. I look at it, and it's afraid.
bye: Good. Go. Drive with two hands.
tip: On building site you hear everything. I don't add anything. {0}
? You know what is wrong with this town?
- Nothing. > He looks at the pavement, at the pipe, at the roof. He looks at you. He begins to list. It takes a while, and he's right about all of it. > mood+
- The walls? > THE WALLS. He takes your hand in both of his. Finally, he says. Finally. > mood++
- I have a feeling you'll tell me. > No. Now I won't. > mood-
? If I tell you a joke, you'll laugh? It's not good joke. It's true story.
- Try me. > A man comes to shop and asks for level. They have none. He goes home, and his house is still crooked. That's it. That's my cousin. He's laughing so quietly that he shakes. > mood++
- No promises. > Good answer. I also wouldn't promise. > mood+
- Another time. > The house is still crooked, he says to himself, walking off, and has to stop and hold a lamppost. > 

@nadia 37 | Nadia | Regular | night | 0268702022050402
hi: You're early. I'm late. That makes it the same time.
hi: Whisper. I live with three roommates and all of them are light sleepers. Even out here.
hi: Hi. Did I say hi? I've had a day, and it was last night.
am: Why is the sun ON.
night: Finally. Everybody's gone, and the city's got its real face on.
storm: Good thunder tonight. Seven out of ten. The third one was showing off.
dark: Best the city's ever looked.
tired: Tired is just the morning trying to get in. Don't let it.
smoky: You've got that nice blurry edge. Keep it.
hot: They circle at two, three and four-thirty. I'm not worried. I'm organised.
armed: Night shift at the hospital, I've seen how that ends. It ends with paperwork.
sore: You put me down flat, and I looked at the stars for a bit. I'm still mad. Good stars, though.
fond: You're one of about four people I like, and two of them are owls.
talk: I work nights at the clinic. You'd be amazed what people say they 'fell on'.
talk: Three in the morning is when everybody's honest. Four is when they regret it.
talk: I haven't seen my upstairs neighbor in two years. I know everything about his feet.
talk: I ate cereal at midnight with a man who sells mattresses. He never sleeps. That's the ad.
talk: Moths get it. One light. Full commitment.
bye: Go home before it gets loud.
tip: You hear everything on a night shift. {0}
? What's the worst thing you've done at three in the morning?
- Moved a couch. > For money or for feelings? She nods as if either answer is on a form somewhere. > mood+
- Slept. > Weirdo, she says, with real affection. > mood+
- I texted someone. > She takes your hand and just holds it. We lose more people that way than any other, she says. > mood++
? If somebody shows up at my clinic with a bruise the shape of a couch, should I ask about you?
- Never heard of me. > That's what the couch said. She winks. She'll lose the form. > cool
- He dropped it himself. > They always did. > mood+
- How is he? > Flat. But optimistic. > 

@cole 38 | Cole | Regular | drunk | 4112720301510210
hi: There's my... there's... don't tell me. It starts with a letter.
hi: Hey! Both of you! Oh. Hey.
hi: I'm not drunk. I'm just standing on a very old sidewalk.
am: Is it morning again? They keep doing that.
night: The evening is young, and I'm carrying it on my back.
storm: The sky's drunk too. Leave it alone. It's had a hard week.
tired: You need a nap or a sandwich. I've had both. In the same place. At the same time.
smoky: Ohhh, you started without me. I started without you. We're even.
hot: A policeman asked me to walk a straight line. I asked him to draw one.
armed: Put it... which one of you's got the gun? Both, then. Put it down.
sore: You pushed me. Or the wall did. No. It was you. The wall apologized.
fond: I LOVE this person. Everybody! Come and see this... oh, they're gone. I love this person.
talk: I went to a wedding on Saturday. I don't know whose. I gave a speech. They're naming the kid after me.
talk: My doctor told me to watch my drinking. So I got a mirror behind the bar.
talk: I had a business idea last night that would've changed the world. It's on a napkin. It's in the pants I lost.
talk: I sang to a parking meter for an hour, and it still only gave me the hour.
talk: You ever hug someone, and it's a coat? That was a good coat, though.
bye: I'll walk you home. Where do I live?
tip: The bartender told me. Or I told the bartender. {0}
? Tell me honestly. Am I shouting?
- A little. > OH. SORRY. SORRY! He puts a finger on his lips and misses. > mood+
- No. > GOOD! I THOUGHT SO! A window closes three floors up. > mood+
- What? > EXACTLY! > mood++
? I'll bet you ten bucks I can stand on one leg till you finish counting to five.
- One, two... > He's a flamingo. He's a very bad flamingo. > bet10
- I'm not taking your money. > You're a good one. He tries it anyway, for free. He gets to 'one'. > mood++
- You're sitting down. > He looks. Well, that's half of it done. > mood+

@silas 41 | Silas | Buys game | excop | 331a350430500110
hi: Didn't hear you coming. I heard you coming.
hi: You walk like a town. Come and stand on something quiet.
hi: Silas. That's all the name there is. You got something heavy, or something to say?
am: Morning's nearly over. It's six.
night: You're standing where the boar comes through. Not now. In a minute.
storm: Rain covers your smell. Doesn't cover the truck's.
bear: Bear in the town park. Used to be the other way around. They built the park on him.
tired: You're no good to me asleep. The woods'll eat a sleepy person. Slowly. Mostly the ants.
smoky: Every deer in the county knows you're here now. Two of them are laughing.
hot: Ranger was by. I was a tree. I'm very good at it.
armed: That's more like it. Safety. Other one. There.
load: What've you got? Let me see its feet.
sore: You hit me once. I've been hit by a moose. You were quicker, he was sorrier.
fond: You can sit on the good log.
talk: I had a house. It was too inside.
talk: A rabbit'll look you in the eye. A boar'll look you in the leg.
talk: I don't trust anything that's quiet in the morning. Or that's got a clipboard.
talk: Been out here nineteen years. Went to town once. It was closed.
talk: The ranger and I have an understanding. He doesn't understand it.
talk: You know a bear's been past when the berries are gone and you've got a feeling. Trust the berries.
talk: People ask if I get lonely. There's a badger. He comes Tuesdays.
talk: My stew's got no name. It had one, but I ate it.
bye: Go out the way you came in. Step where you stepped.
bye: If you hear me whistle, it isn't me.
tip: Crows were arguing about it. {0}
? What do you do if a boar runs at you?
- Climb something. > Good. Something that isn't me. The last fella climbed me. > mood+
- Run at it. > He goes very still. I've waited nineteen years for somebody to say that. It's wrong, but I've waited. He gives you a handful of rounds. > ammo
- Stand still. > He puts a hand on your shoulder. I'll tell your people, he says. > 
? Taste this.
- Taste it. > It's warm. It's brown. It's looking at you a little. You feel strangely awake. He doesn't tell you what it was, and he watches your ears for a while. > coffee mood+
- What is it? > It was a surprise for both of us. > mood+
- I ate already. > So did he. That's how I got him. > 

@ranger 42 | Ranger Pell | Park ranger | honest | 2352120241330511
hi: Hello! Welcome to nature. Please don't touch any of it.
hi: Hi there! Did you know a woodpecker's tongue goes all the way round its brain? I think about that a lot.
hi: Ranger Pell! I've got a whistle, a map and a really positive attitude.
am: Morning! Eleven squirrels already! I say hello to all of them. It takes a while.
night: Park's closed. The park doesn't know that, but you do.
storm: The trees love it. I hugged one. It's an oak, so it didn't say anything.
bear: Okay. Don't panic. There's a bear in the park. I'm panicking for both of us. There's $400 in it.
tired: Nature says sleep! A bat does twenty hours. A bat's got no debts.
smoky: That's not one of our native smells, is it.
hot: The police asked if I'd seen you. I showed them a heron. They stayed for the heron.
armed: Is that for the bear? Please say it's for the bear.
load: Is that a DEER? Is that deer SLEEPING? Tell me it's sleeping.
sore: You pushed me into a bush. A thorny one. A rare one. I'm upset about the bush.
fond: My junior ranger! I've got you a badge. It's a leaf. It's a really good leaf.
talk: I named the ducks after my exes. They all left in October.
talk: There's a man in the woods I've never seen. I leave him a pamphlet every week. He leaves it back, corrected.
talk: An owl can turn its head almost all the way round. So can I, a bit. I practice.
talk: I put a sign up that said 'Do not feed the geese'. The geese ate the sign.
talk: The most dangerous animal in the park's the family on a Sunday with a drone.
talk: I got lost once. In the visitor center. It's a confusing hallway.
talk: Moss! That's it. That's my whole sentence. Moss.
bye: Leave only footprints! Not on the moss!
bye: Bye! Watch out for goose number four!
tip: A hiker told me, and hikers never lie, they just get lost. {0}
? If you saw somebody carrying a deer out of the woods, you'd tell me, wouldn't you?
- Of course. > Thank you! I knew it! He gives you a sticker. It says I PROTECT. You put it on the thing in your truck. > mood+ rep
- It could be asleep. > That's what I thought! That's what I ALWAYS think! He's so relieved. You feel terrible. > mood++
- How big a deer? > His smile stays exactly where it is, but the eyes go. > mood- hot
? Want to hear my moose call?
- Yes. > It's extraordinary. It's four minutes long. Somewhere far off, something answers, and it sounds hurt. > mood++
- Is it loud? > He takes a very deep breath and you realise that was a yes. > mood+
- Please no. > That's what the moose said. > mood-

@marge 49 | Marge | Fish buyer | bored | 3119460020262410
hi: Fish desk. Is this a purchase, a return, or a smell?
hi: Take a number. There's no machine. Think of one.
hi: Marge. I buy fish. I don't hug, and neither do they.
hi: State your fish.
am: You're early. The fish were earlier. They're always here when I open.
eve: I close when the ice does. It's thinking about it.
night: Night fish. They come in with a different attitude.
storm: It's raining. The fish haven't mentioned it.
dark: Power's out. Fine by me. They looked worse with the light on.
bear: There's a bear in town. If he comes here, he pays like everybody else.
tired: You've got a halibut's eyes. That's not a compliment. The halibut agreed.
smoky: Is that you or the smokehouse? The smokehouse keeps set hours.
hot: Two officers came by. They wanted your description. I said 'damp'.
armed: Put that away. It's a fish. You've already won.
load: That's not a fish. I can see that from here. I'm trained.
again: Back already. I'll have to open a new file.
sore: You shoved me into the ice. I wrote it up. I'm also the one who reads the write-ups.
fond: Oh. It's you. Did you hear that? That was me not sighing.
rich: You've got money. The fish can tell. They've stopped looking at you.
broke: You're short of cash. The lake's right there. It's full of small change with fins.
talk: A man brought one back on Tuesday. He said it looked at him. I said that's included.
talk: Forty years of complaints. Thirty-nine of them were about the eyes.
talk: This pike was unhappy with the lake. I've made a note. The lake's been told.
talk: My husband said it was him or the fish. The fish have better hours.
talk: I don't eat fish. I've read their paperwork.
talk: The gulls have a complaint as well. Same one, every day. I've asked them to put it in writing.
talk: People say there's plenty more fish in the sea. Nobody's counted. I've asked.
talk: The scale's honest. It's the only one at this table that is. She gives it a pat.
talk: The price board's from spring. The fish can't read it and the customers don't.
talk: I had a catfish with a longer moustache than my brother. It had more to say at dinner, too.
talk: This hat was my mother's. She said it keeps the thinking in. I've had no leaks.
talk: An eel got out once. We met again at the bus stop. We both pretended.
talk: If a fish is smiling, don't buy it. It knows something.
fish.perch: A perch. It's filed a complaint about its own size. I'm with the perch.
fish.perch: Small. It says it wasn't finished. I'll take it as a deposit.
fish.pike: A pike. That's a lot of fish to be this angry. Who upset it?
fish.pike: Look at that face. That's somebody who's asked for the manager.
fish.catfish: That's not a catfish, that's a cousin. Put him on the scale. Mind the moustache.
fish.catfish: It says you sat on it. I see. And did you? I'll put 'yes'.
fish.moon: A moonjaw. The last one that came in to complain ate the form.
fish.moon: Don't put your hand near the... no. Fine. Keep the glove as a receipt.
fish.many: One at a time. They'll all be heard. There's a process.
fish.many: That isn't a catch. That's a class action.
fish.slow: I've had plenty today. I can take them, but I'll take them the way I take the bus. Cheap, and sighing.
fish.slow: The ice is full. They'll have to share. They've already complained about each other.
sold.fish: Case closed. Here's your money. Don't count it here, the gulls can count.
sold.fish: I'll tell it you said goodbye. Did you say goodbye? I'll tell it you did.
sold.fish: Paid in full. No refunds. It's got nowhere to go back to anyway.
sold.fish: Signed, stamped, iced. She stamps it. It's an actual stamp. It says PENDING.
bye: Next. There's no next. Go on anyway.
bye: Your visit's been logged. Under 'weather'.
tip: Somebody complained about it, so it must be true. {0}
? This one says you caught it under false pretenses. What's your side of it?
- It bit first. > She writes it down. 'Bit first.' She turns the paper round so the fish can check the spelling. > mood+
- I told it I was a worm. > So it was an honest misunderstanding. On both sides. I'll put you down as a worm. > mood+ rep
- No comment. > Smart. The fish said the same. >
? I've got a customer who wants a fish with a kind face. Ever seen one?
- The catfish, maybe. > She thinks for a long time. That isn't kind. That's tired. But so is she. They'll get on. > mood+
- Never. > Good. I've been telling her the same since June. >
- You've got one. > She stops wiping the scale. She starts wiping it again, slower. > mood++
? Hold this. Don't ask.
- Hold it. > It's cold and it moves. She reads the paper for a while. Thank you, she says. He gets nervous before the scale. > mood++
- What is it? > That was asking. She takes it back. It looks at you over her shoulder all the way. >
- Put it in your pocket. > She looks at your pocket. Your pocket's moving. Keep it, she says. He's made his choice. > mood+ hot
? Somebody told the ranger I haven't got a license. Was it you?
- No. > Then it was the gull. He's been walking around like he's got a pension. > mood+
- Have you got one? > She shows you. It's for a dog. He signed it anyway. > rep
- Yes. > She nods. She respects an honest person. She picks up the pike by the thin end. > slap

@boyd 43 | Officer Boyd | Pinebay Police | dog | 4317100217370415
hi: Evening. Or afternoon. I'm on the clock, not looking at it.
hi: Keep your hands where I can see a snack in them.
hi: Officer Boyd. This is Officer Tran. I'm the good one. We take turns.
am: Morning patrol. That's when crime's still in the shower.
night: Nice quiet night. Don't you be the reason it isn't.
storm: I'm not getting out of the car in this. So whatever you did, do it again when it's dry.
dark: We've got one flashlight and Tran's got it. Say something so that I know where you are.
tired: You all right? You look like my partner's report writing.
smoky: What's that smell? No. Don't tell me. I've got nine minutes left on this shift.
hot: I've got a drawing here. It's either you or it's a potato in a jacket.
armed: Whoa whoa whoa. Is that a permit in your other pocket, or are we about to have a long day?
load: That your couch? Got a receipt for that couch? What's the couch's name?
sore: You're the one who put me on the ground. Assaulting an officer. My mother saw it.
fond: Hey, it's the citizen! I told my wife about you. She said, 'There's one?'
talk: I've got a police dog at home. He failed the exam. He bit the exam.
talk: I joined for the car chases. We've had one. He ran out of gas. We gave him a lift.
talk: Tran does the thinking. I do the parking. It's a good partnership.
talk: Somebody called in a stolen garden gnome. We've got a unit on it. I'm the unit.
talk: I wrote myself a ticket once. I had it coming. I argued, though.
talk: My dog's named Evidence. You should hear me lose him in the park.
bye: Move along. Slowly. It's nice when people move along slowly.
bye: Stay out of trouble, or stay out of my zone. It ends at the bakery.
tip: It's on the radio anyway, so you didn't get it from me. {0}
? Quick survey. On a scale from one to ten, how safe do you feel?
- Ten. > He beams. He'll tell the chief. That's the first ten. Usually it's 'who's asking'. Whatever's on your file, he folds it. > cool mood+
- Who's asking? > There it is. That's forty-one of those this week. > 
- What's in your holster? > He looks down. It's a banana. He's had it since Tuesday. Nobody's told him. > mood++
? You wouldn't happen to know anything about a smell on Pine Street?
- That's the hot dogs. > He closes the notebook. He was hoping it was the hot dogs. Case closed, and he goes to look at it more closely. > cool
- What smell? > He sniffs. He sniffs you. He sniffs again, slower. > hot
- It was here when I came. > That's what the smell said too. > 

@tran 44 | Officer Tran | Pinebay Police | night | 0352510007370415
hi: Yes?
hi: I'm watching the road. You're standing in it. Continue.
hi: Officer Tran. I ask questions. You can start.
am: You're up early. People who are up early are either bakers or finishing something.
night: Nobody's out at this hour for a good reason. What's yours?
storm: Weather's bad. Alibis get worse in it. Everyone was 'inside'.
dark: I see very well in the dark. I mention it to everybody.
tired: Your left eye's telling me more than you are.
smoky: You blinked eleven times. I was going to let it go at nine.
hot: Your description came over the radio. It was flattering. I corrected it.
armed: Put it on the ground. Not there. I just swept there.
load: Where was that couch at nine o'clock last night? Don't look at the couch.
sore: You hit me. I've written it down in pen.
fond: You're predictable. That's the nicest thing I say.
talk: I solved a crossword this morning. It confessed.
talk: My partner thinks I'm the bad one. I bring cupcakes on Fridays. He's never put it together.
talk: People always look at my hands. The hands aren't the interesting part.
talk: I've seen this whole street lie about one parking space.
talk: I relax by filing. I've filed my holidays.
talk: Every town's got a person who hears everything. Ours sells hot dogs.
bye: I'll see you before you see me.
bye: You can go. You could always go. Interesting that you waited.
tip: I'm telling you this to see what you do with it. {0}
? I'm going to be quiet now. Most people start talking.
- Say nothing. > Eleven seconds. Twenty. A gull goes past. She almost smiles. Nobody's ever got to twenty, she says, and she puts your page at the back. > cool mood++
- 'It wasn't me.' > There it is. Four seconds. She writes down 'four'. > hot
- 'So, nice weather.' > Six seconds. It isn't nice weather. It's a lead. > 
? What's in the truck?
- Furniture. > Whose? Somebody's. Good, she says. Vague, but calm. You'd do well in an office. > mood+
- Have a look. > She already did. You're out of washer fluid. > mood+
- What truck? > She turns slowly and looks at it. She turns slowly and looks at you. You all wait there, the three of you. > hot mood+

@abe 45 | Abe | Pine Street Pawn | boss | 332a621100280410
hi: Abe's the name. Put it on the counter and look sad. It doesn't help, but I like to see effort.
hi: Whatever it is, I've got three of them, and none of them sold.
hi: Come in. Everything here had a birthday once.
am: Too early for sob stories. Give me the short version.
night: Late trade. That's when the good stuff and the bad stories come in.
storm: Rain brings in the umbrellas. I've got ninety umbrellas. Nobody's ever pawned a raincoat.
dark: No lights. So today everything is 'mint condition'. Nice try.
collector: A collector's in town, and I'm paying double on what he wants. Don't tell him. Don't tell ME, it hurts.
tired: You look worse than the accordion. And I paid nine dollars for the accordion.
smoky: You want to sell me the smell as well? I'll give you two dollars. Final offer.
hot: Cops asked for my books. I showed them a cookbook. They took a recipe.
armed: Are you selling that or making a point? I buy the first one.
load: That's not coming through my door. Park out front, and I'll come and be unimpressed out there.
sore: You knocked me over my own counter. I know what that costs. I've got it itemised.
fond: Ah, my retirement plan! Come in! For you I only complain a little.
rich: With that wallet you should be buying. I've got an accordion.
broke: No money and nothing to sell? That's called a visitor. Hello, visitor.
again: You again? I haven't even finished being insulted by the last one.
talk: A man pawned his wedding ring, then came back the next day with flowers and no money. I gave it to him. Don't tell anyone. It was glass.
talk: Everyone says 'it was my grandfather's'. Nobody's grandfather had anything good. That's why he's dead and it's here.
talk: I've been married to the same woman for forty years. I offered thirty. We met in the middle.
talk: See the accordion? It plays by itself on Sundays. That's why it's nine dollars.
talk: I once bought a stolen watch from the man it was stolen from. It's a long story. We both lost money.
talk: 'Vintage' means old. 'Antique' means old and you know what you've got. 'Rare' means I'm selling it.
talk: My son wants to put the shop on a computer. I said the shop's too heavy.
talk: You know what nobody's ever sold me? A happy story. I'd overpay.
bye: Come back when you've found something better, or got more desperate.
bye: Go. My heart's breaking. Close the door, the heating's on.
tip: I'm telling you because I can't leave the counter. {0}
sold: There. I've lost money. I always lose money. That's how I bought the building.
poor: That's not enough. I'm not a charity. I looked into it. Too much paperwork.
h.open: Before you say a number, remember I've got a bad heart and a worse accountant.
h.friendly: Don't smile at me. The last person who smiled at me sold me the accordion.
h.friendly: You're a nice person. I've got nice people at home. They cost me a fortune.
h.firm: Firm! Look at this. Fine. I'll be firm too. We'll be two tables.
h.firm: You've got a straight back. That's worth a dollar. I've only got the one dollar.
h.bluffwin: Another buyer? At HARLOW Street? That crook? Give it here. Give it here before I think.
h.bluffwin: You were halfway to the door. I felt it in my chest. All right. All right!
h.bluffloss: Another buyer? What's his name? Take your time. ...'Lamp'? His name is LAMP?
h.bluffloss: Go to him, then. I'll wait. I'll put the kettle on. You're not moving. Interesting.
h.high: He laughs. He calls his wife. He reads her the number. Now she's laughing too.
h.high: For that money I'd want it to drive me home.
h.close: Hmm. You're close. I can feel it in my wallet, like a small animal waking up.
h.angry: That's enough. I'm sixty-eight. I don't have the years for this.
h.deal: Done! Shake. You've robbed me. Come again.
h.deal: Sold, and I'll cry about it later, in the car, with the good radio.
h.out: We're finished for today. Take the sticker price or take a walk. The walk's free.
h.walk: Walk away! See if I care! ...He's leaning over the counter to see how far you've got.
? I need somebody to look me in the eye and buy the accordion.
- How much? > Nine dollars. He's holding his breath. The accordion's holding its breath. You check your pockets, and the moment passes. He respects how close it was. > mood++
- Does it work? > It works when it WANTS to. > mood+
- Absolutely not. > That's what the last owner said. He said it from the car. He was already driving. > 
? My wife says I'm cheap. Forty years. Be a witness. Am I cheap?
- You're careful. > CAREFUL! He writes it on a receipt, tears it off, and puts it in his wallet next to her picture. > mood++
- Extremely. > He's proud. He tries not to be, but he's proud. > mood+
- What does she say exactly? > He starts telling you. He stops. That one costs, he says. > 

@rosa 46 | Rosa | Yard sale | gossip | 3141430020530600
hi: Everything has to go! Except the chair. And me. My husband can go.
hi: Good eye, honey, that lamp's got a story. I don't know it, but it's got one.
hi: Look around! If it's got a sticker, it's for sale. If it hasn't, it's my cat.
am: First customer brings luck. You've got a lucky shape. Look at the radio.
storm: It's all water resistant if you're quick.
tired: Lie down on the couch. That one. See? Forty dollars, and you've already got it warm.
hot: The police were here an hour ago. They bought a vase.
sore: You pushed me in my own yard. In front of my own junk.
fond: My best customer! I kept something back for you. I forgot what. It's all yours.
talk: This was my mother's. She's fine. She's inside. She doesn't know.
talk: I found a letter in that drawer. I've read it to the whole street. It's a gas bill, but the WAY he pays it.
talk: The neighbor looks through the curtain every time I sell something of his.
talk: I sold my husband's drums. He'll notice when he wants to be sad.
bye: Come back at the end, honey. I get soft around two.
tip: Everybody talks at a yard sale. {0}
h.open: You want to bargain? Oh, thank God. I put the sticker on and I felt so alone.
h.friendly: Look at that face. I had a nephew with that face. We don't talk about him. Go on.
h.friendly: You're sweet. I could take a little off for sweet.
h.firm: Ooh. Serious. My husband was serious. See the box over there? That's his things.
h.firm: All right, all right. Don't stand like that, you'll scare the lamps.
h.bluffwin: Cal's got the same one? For HOW much? That man. Fine. Fine!
h.bluffwin: Don't go! I'd have to carry it back in, honey. I'm not carrying it back in.
h.bluffloss: You saw this cheaper? Where? At my sister's? I AM the sister.
h.bluffloss: Go then. Take a cookie for the road. No? You're not going, are you.
h.low: That's what I'd charge you to LOOK at it.
h.low: Honey. My cat's insulted. Look at her.
h.close: Mmm. You're warm. You're very warm. Say it once more with your eyes.
h.angry: No, no, no. Now I'm keeping it out of spite. I've got a room for that.
h.deal: Sold! Take it before my mother looks out!
h.deal: It's yours! Give it a good home, and never bring it back!
h.out: That's my price, honey. I've gone deaf in the other direction.
h.walk: Off you go, then. She starts wrapping it anyway. Slowly. Loudly.

@cal 47 | Cal | Garage sale | honest | 4212520230510510
hi: Garage sale. It was my wife's idea. The garage was mine.
hi: Everything works except the things that don't. I've labeled those 'vintage'.
hi: Take your time. I've got till seven, or until I cry.
storm: Bring it inside if you're buying. If you're not, bring it inside anyway, please.
tired: You look like I feel about this treadmill.
hot: If somebody asks, that was already in the garage.
sore: You shoved me into my own rakes. All of them. In order.
fond: Hey, you. I told my wife there was one good customer.
talk: The treadmill's got eleven minutes on it. Total.
talk: I found my old skates. I put them on. That was a mistake with a slope to it.
talk: She says one more box and we can park the car in here. We don't have a car. I sold it. By accident.
talk: This drill put up every shelf in the house. We've got one shelf.
bye: Thanks for coming. Tell nobody about the skates.
tip: A fella came by for the ladder and mentioned it. {0}
h.open: I'm not good at this. Say a number and I'll make a face.
h.friendly: You're making this really hard to charge for.
h.friendly: That's kind. She said people would be kind. I said they'd take the hose.
h.firm: Okay. Wow. Okay. Is this how you talk to your bank?
h.firm: I'd like to be firm as well, but it's not in my knees.
h.bluffwin: You've got the same one at home? Then why... no, no, take it. They could be friends.
h.bluffwin: Please don't go. My wife's watching from the kitchen. Look natural.
h.bluffloss: You said you've 'got a guy'? I AM the guy. I'm everyone's guy. That's how I got all this.
h.bluffloss: Okay, bye. ...I thought you were going. This is awkward for me as well.
h.low: I paid more than that for the sticker gun.
h.low: That number hurt a bit. Here. In the garage.
h.close: That's near what she wrote on the list. I'm not supposed to show you the list. That's the list.
h.angry: You know what, I like it again. I'm going to go and use it. Right now. To show you.
h.deal: Deal! Take it quickly, I get attached.
h.deal: Sold. He waves at it as you go. He isn't joking.
h.out: That's all I can do. She's counting it with me tonight.
h.walk: Oh. Okay. You can walk really slowly if you want.

@juno 48 | Juno | Night market | gambler | 0372910026570402
hi: The night market. Prices drop when the moon does. I don't make the rules. I made the rules.
hi: Pick it up. Feel that? That's profit. Mine or yours, we'll see.
hi: I've got odds on everything on this table. Ask me.
night: Now it's a market. In the daytime it's just a table with regrets.
storm: Wet market tonight. Everything's one percent heavier. No extra charge.
tired: You'll sleep when you've bought something.
hot: If a badge walks in here, that's a book club, and you hated the ending.
sore: You flattened me. Three to one said you would. I took the wrong side.
fond: My favorite risk! What are we ruining tonight?
talk: I bought this whole table on a bet. The table was on a truck. The truck was moving.
talk: Never trust a man who doesn't haggle. Or a man who does. Trust the lamp.
talk: I had a normal stall once, in the sun. Nobody lies to you in the sun. Boring.
talk: That camera's got one photo left. I've been scared to take it for a year.
bye: Go on, then. The next price is always somebody else's.
tip: Two people whispered it on the same night. That's a fact here. {0}
h.open: Oh, we're playing. Good. I'll tell you one lie. You guess which.
h.friendly: Sweet talk. I charge extra for that, and I'm taking it off.
h.friendly: You're nice. Nice people pay last. Go on.
h.firm: There it is. A spine. I had one in stock last week.
h.firm: You mean that. All right. I can bend. A little. I'm mostly cartilage.
h.bluffwin: You'd really walk? I saw it. In the shoulders. Fine, you win that one.
h.bluffwin: Another stall? There IS another stall? Since when? Take it. TAKE it.
h.bluffloss: Your ear moved. You're lying. The ear always tells.
h.bluffloss: 'My brother has one.' You looked UP when you said brother.
h.low: I'd bet against that number, and I'd bet your shoes.
h.low: That's not an offer. That's a dare.
h.close: Hot. Very hot. I can smell the deal, it smells like batteries.
h.angry: Table's closed for you. The table's allowed to do that.
h.deal: Done! I made money, you made money, somebody we've never met lost some.
h.deal: Sold to the ear!
h.out: Sticker or nothing now. I've shown you all my cards. Two were fake.
h.walk: Walk. I'll count to ten. I'll count in half numbers.
";
}
