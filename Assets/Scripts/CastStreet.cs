// Temperaments for everybody without a name of their own. {dog} {kin} {food} {street} {past} {n} {you}
// are filled from the person's own number, so one stranger always has the same dog. See Cast.cs.
public static partial class People {
    const string Street=@"
@drunk 101 | Somebody | Had a few | drunk | 0
hi: Hey. HEY. No, wait. Hey.
hi: You've got a very kind face. Both of them.
hi: I'm fine. The street's had a bit much.
hi: Don't tell me your name. I'll guess. Is it 'officer'?
am: This isn't a morning drink. It's a very late one.
night: Night's young! I'm not. I'm {n}.
storm: Somebody's spilled the sky.
dark: Did I go blind, or did everybody else go out?
tired: You need a drink. Or a bed. Or a bed with a drink in it.
smoky: Ohhh, you're on the other bus. How's the other bus?
hot: They went that way! Or I went that way. Somebody went.
armed: Is that a gun, or are you pleased to... no, that's a gun.
load: You need a hand with that? I've got two. I can only find one.
sore: You're the floor guy! You showed me the floor!
fond: This one! This one's my best friend! What's your name?
talk: I've got a dog called {dog}. I had. I HAVE. He's at home. I'm the one who's lost.
talk: My {kin} says I've got a problem. I've got loads. That's one of the smaller ones.
talk: I had {food} for breakfast. It was yesterday, so it was dinner.
talk: I used to be {past}. Then I found out that you have to go every day.
talk: You ever wave at a mannequin for a really long time? She waved first.
talk: The trick's to drink water in between. In between what, I never found out.
talk: I've been walking home since Tuesday. Nobody can say I'm not trying.
talk: I shook hands with a door. Very firm. Good door.
talk: I'm not lost. I know where I am. I just don't know where that is.
talk: They changed the stairs in my building. There's one more. Every night, one more.
talk: I love this town. I've fallen on every bit of it.
talk: I called my {kin} at four in the morning to say sorry. He said what for. I said for calling.
talk: That bench and me have an understanding.
talk: I had a bike when I went out.
bye: Go home safe! Take me with you!
bye: I love you, stranger! That's not the drink! It's a bit the drink!
tip: Shh, shh. Lean in. Not that much. {0}
tip: A fella told me this before he fell off his chair, or I did. {0}
sale: Is it the kind that makes you sleepy or the kind that makes you a genius?
win: HA! Never bet against... what were we betting on?
lose: You won? How? I wasn't even ready. I wasn't even STANDING.
bark.shot: Not guilty!
bark.shot: Was that my knee?
bark.carry: That was me yesterday!
bark.carry: Do me next!
bark.down: He's got the right idea.
bark.down: Save me a spot, pal!
bark.couch: Taxi!
bark.couch: Is that going my way?
bark.horn: Good NIGHT to you too!
bark.horn: Beautiful. Again!
bark.pass: You're walking very fast for a building.
bark.pass: Evening, your honor.
bark.pass: Don't step on the line, it's asleep.
bark.bump: Sorry! My fault! Whose fault?
bark.bump: Steady! One of us has to be!
? Which way's my house?
- Left. > He goes right. With total confidence. You've done your best. > mood+
- What does it look like? > Like a house! With a... he draws it in the air. It has a chimney and a sun with a face. > mood+
- You're leaning on it. > He turns round and hugs the wall. HONEY, he shouts, I'M HOME. A window opens. > mood++
? Lend me five bucks. I'll pay you back when I'm somebody else.
- Here you go. > He kisses the bill, then your hand, then a lamppost. You've made three friends. > pay5 mood++ rep
- Pay me back first. > He thinks. He goes through every pocket. He gives you five dollars and a button. Somehow you're up. > cash5
- No. > Fair. That's what I'd say if I were me. > 
? I'm going to tell you something I've never told anybody. Ready?
- Ready. > He puts both hands on your shoulders and says nothing for a very long time. Then he says 'soup'. He's crying. So are you, a bit. > mood++
- You told me yesterday. > And you STAYED? > mood+
- Not here. > You're right. The pigeons. > 

@stoner 102 | Somebody | Very relaxed | stoner | 0
hi: Oh, hey. I was just thinking about you, before I knew you.
hi: Whoa. You came out of nowhere. Like, everyone does.
hi: Heyyy. Stand in this bit. It's warmer. That's the sun.
hi: Do you hear that? No? Me neither. It's so good.
am: They should start the day later. Like Thursday.
night: Streetlights are just little suns that got a job.
storm: Every drop's got somewhere to be, man.
dark: Now it's the same color everywhere. Fair.
bear: I met the bear. He's going through something.
tired: Your eyes are, like, half a movie.
smoky: Heyyy, you're in here too. How'd you get in here?
hot: There's a lot of blue in the air today.
armed: That thing's making my shoulders go up.
load: Dude. You're carrying a place to sit down. Just... sit down.
sore: You knocked me over, and I was mid-thought. I never got it back.
fond: You've got the good weather around you.
talk: {dog}, my dog, looked at me this morning like he'd paid the rent.
talk: I ate {food} so slowly that it was breakfast and lunch.
talk: I was {past} for a while. I was good at the pauses.
talk: If you say 'spoon' enough times, it's gone.
talk: My {kin} asked where I see myself in five years. I said around.
talk: I put my keys somewhere clever. That was in June.
talk: You know how your feet are really far away? Like, all the time?
talk: A cloud followed me home once. It was nice to be picked.
talk: I tried to meditate, but I was already doing it.
talk: Escalators are just stairs that believe in you.
talk: I watched a snail cross {street}. I cleared my afternoon.
talk: What if we're the ones on the leash?
talk: I didn't forget my shift. I remembered it differently.
talk: I love bread. That's not a joke. That's just how I'm doing.
bye: Go slow. Or go fast, slowly.
bye: Later, traveler. Mind the air.
tip: It came to me, and also somebody told me. {0}
tip: I think this was real. {0}
sale: You just say it out loud? In the daylight? You're so free.
sale: Is it the lemony one? I like the lemony one. It's got plans.
win: Whoa. I won. I feel bad for the coin.
lose: It's fine. Money's just paper that got told a story.
bark.shot: That was a really loud idea.
bark.shot: Nope. Nope, nope. Not my reality.
bark.carry: Aw. Uppies.
bark.carry: That's what trust looks like.
bark.down: Respect.
bark.down: He's listening to the ground.
bark.couch: The couch is going OUT, man. Good for it.
bark.couch: Can I sit on it while you walk?
bark.horn: That's a G. That's a really angry G.
bark.horn: Shhh, little truck.
bark.pass: Nice walk. Is it yours?
bark.pass: You smell like a good idea.
bark.pass: Slow down, you're ahead of your shadow.
bark.bump: Whoa. We shared a molecule.
bark.bump: You walked right through my thought.
? Where do you think all the left gloves go?
- To the right gloves. > His mouth opens. He sits down on the curb. He'll be there a while, and he's never been happier. > mood++
- Your {kin}'s house. > You know, that would explain a LOT. > mood+
- I don't care. > And that's how they get away with it. > mood-
? I've got half a sandwich and I don't know whose. You want it?
- Sure. > It's {food}. It's also the best thing you've eaten this week, and neither of you will ever know why. > coffee
- Whose was it? > Mine, he says, looking at it for a long time. It was mine the whole time. > mood+
- Hard pass. > More for me, or whoever. > 
? If I gave you a joint, would you promise to look at a tree?
- I promise. > He's serious about this. Any tree. But look at it. > joint
- Which tree? > He gets quite emotional that you asked. > mood++
- I'm more of a bush person. > Whoa. Okay. That's... no, that's valid. > mood+

@boss 103 | Somebody | Very busy | boss | 0
hi: Two minutes. You've used eight seconds.
hi: If this is about the parking space, I own it. I don't own it. But I will.
hi: Walk and talk. You talk. I'll walk.
hi: Do I know you from the conference? No? You know ME from the conference.
am: I've been up since four. I've fired two people, and one of them was my alarm.
night: Tokyo's open. I don't work with Tokyo. I just like to be ready.
storm: Send the rain an email.
dark: A power cut. So nobody in this town has a backup plan. Noted.
collector: That collector's buying high. I respect it. I'd have bought him.
tired: Sleep is for people with a pension.
smoky: You smell like our creative department.
hot: I don't know you, I've never met you, and my lawyer's faster than your lawyer.
armed: Is that how you negotiate? Bold. Aggressive. Point it at Accounting.
load: You're moving that YOURSELF? Delegate, for God's sake. There's a couch on you.
sore: You put me on the pavement in a nine-hundred-dollar jacket. I sat there and calculated.
fond: You've got potential. I've said that to four people. Two of them are me.
rich: I can smell money on you. It smells like somebody who still counts it.
talk: I sold my first company at {n}. It was a lemonade stand. I kept the lemons.
talk: My {kin} asked me for a loan. I asked for a pitch deck. He cried on slide two.
talk: {dog} has a passport and a trust fund. He's a dachshund.
talk: I eat {food} at my desk so that nobody thinks I'm happy.
talk: I don't take vacations. I take calls near water.
talk: I started as {past}. I tell people I was in 'solutions'.
talk: I said 'let's not boil the ocean' to my wife on Sunday. We were making pasta.
talk: I've got three phones. One's for the other two.
talk: I once shook hands so hard that we merged.
talk: People say money doesn't buy happiness. Those people should see my boat. I haven't seen my boat.
talk: I put a chair in my office that nobody can get out of. Best deals I've ever made.
talk: Somebody said 'have a nice day', and I asked by when.
talk: I'm the youngest person in my gym at five in the morning. I'm the only person.
talk: I've got a plan for this whole street. It's mostly parking.
bye: My assistant will be in touch. I don't have an assistant. I'll do a voice.
bye: Good meeting. Terrible location.
tip: This is worth ten times what I'm charging you. {0}
tip: Strictly off the record, which I also own. {0}
sale: For the art department. Naturally. What's the bulk rate?
sale: I need this for a retreat. A retreat from my family.
win: And THAT is why I have a boat.
lose: I'll write it off. I write everything off.
bark.shot: I don't have TIME for this!
bark.shot: Get down! I'm worth more than you!
bark.carry: Now that's outsourcing.
bark.carry: Does he have insurance?
bark.down: Lunch break?
bark.down: Somebody bill him for that.
bark.couch: Is there a permit for that couch?
bark.couch: That's a two-man job and you're neither.
bark.horn: I'm ON A CALL!
bark.horn: That lane's MINE!
bark.pass: No, YOU hang up.
bark.pass: I'll need that by yesterday.
bark.pass: Synergy. Synergy. No, SYNERGY.
bark.bump: Do you know what this shoulder COSTS?
bark.bump: Schedule that next time!
? I'll give you one question. Free of charge. Go.
- How do you get rich? > Buy a thing. Sell the thing. Don't fall in love with the thing. He looks at the sea. I had a kayak, he says. > mood+ rep
- Are you happy? > He opens his mouth. All three phones ring. He answers none of them, and for about four seconds he looks like a kid. > mood++
- What time is it? > You wasted it. I've never been so impressed. > mood+
? I need somebody to hold this phone and say 'he's in a meeting' until it stops ringing.
- 'He's in a meeting.' > Perfect tone. Bored, with an edge. He puts twenty dollars into your hand and walks off smiling at nobody. > cash20
- 'He's right here.' > It's his mother. He takes it. He says 'yes, Mom' nineteen times. > mood-
- Not my job. > Correct. That's the first thing I'd teach you. > 
? Flip a coin with me. Twenty. I haven't felt anything since March.
- You're on. > He watches the coin like a man watching a sunrise. > bet20
- Twenty's a lot for me. > It's a lot for me as well. I just don't have anybody to say it to. > mood+
- Try yoga. > I BOUGHT yoga. The studio. It's a parking garage now. > 

@nut 104 | Somebody | Knows things | nut | 0
hi: You're not on my list. Why aren't you on my list?
hi: Quick, what year is it? Good. They got to you as well.
hi: Shh. The mailbox is listening. Hello, mailbox.
hi: Stand still. They only see things that apologise.
am: The birds start at five. Who told them five?
night: Look up. Count them. There was one more yesterday.
storm: That's not weather. That's a RESET.
dark: They turned it off so we couldn't see them turn it on.
bear: A bear. In a park. With no luggage. Think about it.
crate: A crate 'fell' off a truck. Sure. And I 'fell' off a roof.
tired: Good. Don't sleep. That's when the updates come.
smoky: Smoke's the only thing they can't fold.
hot: You're being followed. I should know, I started it.
armed: At last, a person with an umbrella for the real rain.
load: What's in the couch? No. What's IN the couch?
sore: You knocked me down on a Tuesday, at a drain. That's no accident. That's a map.
fond: You blink in the right order.
talk: {dog} barks at the television, but only during the weather.
talk: I used to be {past}. That's what I've got written down, anyway.
talk: Ask yourself why there are {n} lampposts on {street}. Don't answer here.
talk: My {kin} got a new phone and stopped blinking.
talk: Soup's the same temperature in every restaurant. EVERY restaurant.
talk: I ate {food} and I could taste the paperwork.
talk: The bank gives you a free pen. Nothing's free. So what's the pen writing down?
talk: I've never seen the back of the moon and the mayor in the same room.
talk: You know who invented Wednesday? Exactly. Nobody'll tell you.
talk: I taught myself to sneeze backwards, so they can't use it.
talk: Traffic cones. Who puts them out? Have you ever seen one arrive?
talk: They say it's decaf. They SAY.
talk: I found a door in my basement. It goes to my basement.
talk: Pigeons don't have knees. Look it up. You can't. It's been removed.
bye: We never spoke. Say it. We never spoke.
bye: Go. Don't run. Don't walk either.
tip: I worked this out with string. {0}
tip: Read between the lines. The lines are: {0}
sale: Does it hide me from the towers? It does, doesn't it. How much for the whole roof?
win: I KNEW it. The coin's one of ours.
lose: Heads. Of course it was heads. It's always been about heads.
bark.shot: It's STARTING!
bark.shot: Page forty! Page FORTY!
bark.carry: They've got another one!
bark.carry: Check his neck for a barcode!
bark.down: Don't wake him! He's still downloading!
bark.down: That's how they grow the new ones.
bark.couch: The couch knows too much.
bark.couch: That's not a couch. That's a delivery.
bark.horn: Three beeps! That's the SIGNAL!
bark.horn: I HEAR you! I'm not READY!
bark.pass: Nice disguise.
bark.pass: You're early. The other you was just here.
bark.pass: Blink twice if it's still you.
bark.bump: First contact! I KNEW it!
bark.bump: What did you put in my pocket?
? Look at this photo. What do you see?
- A parking lot. > And what's NOT in the parking lot? He nods slowly. You nod slowly. You have no idea why you're nodding. > mood+
- The truth. > He clutches your sleeve. Seven years I've been showing people that photo, he says. It's upside down, by the way. > mood++
- Your thumb. > He turns it around. He turns pale. That's NOT my thumb. > mood+
? I'm putting together a team. Can you do anything unusual?
- I sell junk. > Supply chain, he whispers. He crosses something off. That's the last seat filled. > mood+ rep
- I can keep a secret. > Tell me one. You see? He doesn't. HE DOESN'T. You're in. > mood++
- Not a chance. > That's what the last leader said. > 
? Give me ten dollars and I'll tell you who's behind it all.
- Here's ten. > He looks left. He looks right. 'Gary,' he says. He walks backwards until he's gone. > pay10 mood++ rep
- Is it Gary? > He runs. You've never seen a person run like that. > mood--
- Behind what? > Oh, you sweet summer thing. > 

@bored 105 | Somebody | On a break | bored | 0
hi: Hey. I'm on my break. I've been on it since ten.
hi: Is this going to be a whole conversation?
hi: Mm? Sorry. I was looking at that wall.
hi: Hi. That's my whole hi.
am: Morning. Allegedly.
night: One more hour and I can go home and be tired somewhere else.
storm: Great. Now it's wet AND a Tuesday.
dark: Power's out. So we all get to go home, right? Right?
tired: You look like my manager's voice.
smoky: Lucky.
hot: The cops asked me if I'd seen anything. I said I try not to.
armed: Is that going to be loud? I've got a headache coming.
load: You look like you're having a day. Is it a good couch, at least?
sore: You knocked me over. Honestly, it was the most that's happened all week.
fond: Oh, it's you. I did a small smile. Did you see it? It's over.
talk: I get paid by the hour. The hour doesn't get paid at all.
talk: I told my {kin} I was {past}. It sounded better than 'here'.
talk: I've watched that traffic light {n} times. Red's the best one. It commits.
talk: I had {food} for lunch. It had me, mostly.
talk: I've got a degree in marine biology. I sell phone covers.
talk: {dog} sleeps nineteen hours a day, and nobody calls him 'unmotivated'.
talk: They gave us a team-building day. We built a tower. It fell. We learned that.
talk: My name badge says 'trainee'. I'm thirty-one.
talk: I practice my resignation in the shower. It's got a second verse now.
talk: The most exciting thing on {street} is when the bin truck reverses.
talk: I don't hate mornings. I hate what they lead to.
talk: I said 'you too' when the waiter said enjoy your meal, and I moved apartments.
talk: Someone asked me about my passions. I said lunch. He wrote it down.
talk: I've got a five-year plan. It's to still be sitting.
bye: Okay. Well. That happened.
bye: Bye. Close the outside behind you.
tip: I wasn't listening. It just went in. {0}
tip: This'll matter to you more than it does to me. {0}
sale: Will it make the shift shorter? Will it make it FEEL shorter?
win: I won. Wow. Is this a feeling? It's gone.
lose: Yep. That tracks.
bark.shot: Can I go home now?
bark.shot: Not on my break. Come on.
bark.carry: I'd like that. Where do I sign?
bark.carry: Is that a service?
bark.down: Goals.
bark.down: Wish I'd thought of that.
bark.couch: Take me with you.
bark.couch: Finally, something's moving.
bark.horn: Yeah, yeah.
bark.horn: Somebody's got somewhere to be. Weird.
bark.pass: Is it five yet?
bark.pass: Mm.
bark.pass: Don't let them see you hurry. They'll expect it.
bark.bump: Cool. Something happened.
bark.bump: Ow, I guess.
? If you had my job for one day, what'd you do first?
- Quit. > You'd have to fill in a form. The form's on the third floor. There isn't a third floor. That's how they keep us. > mood+
- Take a break. > From what? Then it lands. Whoa, she says. You're management. > mood+
- Sell your chair. > It's a good chair. That's when she starts to look at everything in there with new eyes. > mood++ rep
? Someone left twenty bucks in the break room fridge. In the fridge. Do I take it?
- Take it. > Split it with me and it's not stealing. It's a merger. > cash5 mood+
- Leave it. > That's what I did. Then I ate the yogurt next to it. I'm not a saint. > mood+
- It's a trap. > It IS cold money, she says, and stares at the building for a while. > mood+
? Can you just stand there for a minute? If I'm talking to someone, I'm 'engaging'.
- Sure. > You stand there. She stands there. It's the best minute of the shift. She hands you her second coffee. > coffee
- And what do I get? > The pleasure of my company. She thinks about it. Yeah, okay, that's fair. > 
- I've got a job as well. > Ew. > mood-

@fisher 106 | Somebody | Old sailor | fisher | 0
hi: Ahoy. Sorry. Hello. Forty years of ahoy.
hi: Wind's turning. So's my stomach. Sit with me a while.
hi: You've got the walk of a man who's never been sick over a rail.
hi: Come closer, the sea took this ear.
am: Best bite's at dawn. Of the fish, or of the breakfast.
night: You can hear the harbor chain at night. It's the only thing that's kept its promises.
storm: Now THAT'S a sky. Red one side, black the other. My ex had a coat like it.
bear: A bear's just a walrus with ambitions.
crate: Lost cargo's finder's cargo. That's sea law. I'm not on the sea any more, but still.
tired: You need a hammock and somebody to stop the boat.
smoky: Smells like the engine room on the {dog}. Good ship. Bad engine.
hot: Coast's not clear, sailor. Go round the point.
armed: We had a harpoon on board. Only ever hit the captain.
load: Heave on the breath out! Ho on the breath in! No, the other... never mind.
sore: You sent me overboard on dry land. That takes a talent.
fond: I'd have had you on my crew. Not near the wheel.
talk: Lost my boot to a pike in '91. He's wearing it. I've seen him.
talk: The {dog} was the finest boat I ever sank.
talk: I was {past} before I went to sea. That's WHY I went to sea.
talk: I ate {food} every day for {n} days off the coast. I still dream about it. Badly.
talk: My {kin} gets seasick in the bath.
talk: A mermaid's just loneliness with a good haircut.
talk: You can't trust a calm sea or a quiet cook.
talk: I've got a tattoo of a map. I've put on weight. It's a bigger country now.
talk: I once steered by the wrong star for a week. It was a plane.
talk: Gulls remember faces. That one's got a cousin who remembers mine.
talk: I proposed on a pier. She said yes, and I said 'to what?' The wind, you see.
talk: The sea gives and the sea takes. Mostly hats.
talk: I tied a knot in 1974 that nobody's got open yet. My sweater's still attached.
talk: Never name a fish. It makes supper very quiet.
bye: Calm water to you, and a dry pair of socks.
bye: If I'm not here tomorrow, I'll be over there.
tip: Came in with the last boat. {0}
tip: The gulls are all talking about it. {0}
sale: Is it for the joints? The knees, I mean. Well. Both.
win: Never gamble with a man who's drowned twice.
lose: Ah, the sea's taken worse.
bark.shot: Man the pumps!
bark.shot: Was that the harbor gun?
bark.carry: Man overboard! No, man over shoulder!
bark.carry: Mind his head on the bulkhead!
bark.down: Shore leave got him.
bark.down: Roll him on his side, he'll float better.
bark.couch: Heave! HO!
bark.couch: That'll never fit in the lifeboat.
bark.horn: Foghorn! Starboard side!
bark.horn: Same to you, captain!
bark.pass: Mind the swell.
bark.pass: You're listing to port, friend.
bark.pass: Red sky. Or that's the pawn shop.
bark.bump: Port side, you barnacle!
bark.bump: Mind your bow!
? What d'you reckon that is, out there on the water?
- A boat. > It's a boat. He's quiet for a time. It's always a boat, he says. I keep hoping. > mood+
- Your boot. > He's on his feet. He's got tears in his eyes and a hand on your arm. GERALD, he roars at the bay. GERALD! > mood++
- The other side. > Never been. Heard it's just people looking at us. > mood+
? I'll teach you a knot or tell you a secret. Not both, there's not enough day.
- Teach me the knot. > It takes a minute. You can't get your hand out. He says that's how you know it's right. He leaves you with it, and it does help with the straps. > part
- The secret. > Fish don't bite when it rains because they think they're already on land. He pats your arm. Use it wisely. > mood+
- Neither. > A sensible head. You'd have lived. We all would've, with you. > mood+
? Loan an old sailor a cigarette's worth of company?
- Pull up a bollard. > You sit there. He says nothing at all for a good while. It's a very good while. > mood++
- I'll loan you five bucks. > He holds it up to the light, out of habit. Then he folds it into a tiny boat and gives you the boat. It's your five dollars. You keep the boat. > mood++ rep
- I don't smoke. > Nor do I. I just miss the matches. > 

@busker 107 | Somebody | Between shows | busker | 0
hi: Any requests? I know four songs. Two of them are this one.
hi: You look like a chorus. Has anyone told you that?
hi: Hey! You were at the show! No? Nobody was. It's fine.
hi: Sorry, I'm tuning. I'm always tuning. I don't have a guitar.
am: Doing a morning set for the pigeons. Tough crowd. One left.
night: You feel that? That's the hour when everything's in minor.
storm: The rain keeps perfect time. I hate it.
dark: No amps. No lights. No excuses. Oh no.
collector: The collector offered me money for my songbook. To stop.
tired: You've got a ballad under your eyes.
smoky: Ahh, that's a stage smell. That's a real stage smell.
hot: Cops shut down my set. It wasn't even plugged in.
armed: Please, I've got a gig on Friday. I haven't, but please.
load: Need a roadie song? 'HEAVY. HEAVY. OH LORD, IT'S HEAVY.' Free of charge.
sore: You knocked me flat. I got a B side out of it.
fond: There's my front row!
talk: I wrote a song about my {kin}. He asked for royalties and an apology.
talk: {dog} howls on the off beat. He's a better drummer than my drummer.
talk: Before music I was {past}. I still miss the applause.
talk: I've been nearly famous for {n} years. It's basically a career.
talk: I played a wedding on {street}. They split up during my set. I'm THAT good.
talk: I got paid in {food} last night. I've had worse contracts.
talk: A guy threw a coin, and it hit me in the eye. Quarter. I'd have liked a dollar, but not in the eye.
talk: I changed my stage name to 'Free Entry'. Best turnout I ever had.
talk: I can't read music. I can read a room, though. It says 'exit'.
talk: My best song's about silence. It's nine minutes. You need to buy a drink.
talk: They say you should suffer for your art. I've got everybody else doing it too.
talk: I sold out last week. The snack stand. We ate everything.
talk: I'm big in a town with one bench.
talk: The critics called us 'present'.
bye: You've been great! Tip your lampposts!
bye: Catch me next week! Same corner! Different key!
tip: It scans, so it's probably true. {0}
tip: I overheard this in a rest. {0}
sale: For the writing process. It's a process. How much for the bridge AND the chorus?
sale: The last album was sober. That's what the reviews said as well.
win: I WON! I've never won! Is there a stage?
lose: Good. I needed a second verse.
bark.shot: That was flat!
bark.shot: Encore? No! NO encore!
bark.carry: Crowd surfing! Finally!
bark.carry: That's how I left Belgium.
bark.down: Tough crowd.
bark.down: He couldn't handle the bridge.
bark.couch: Put it stage left!
bark.couch: That's a better rider than we ever got.
bark.horn: Wait for your SOLO!
bark.horn: Oh, that's sharp. That's really sharp.
bark.pass: Boom, tss.
bark.pass: You walk in five-four. Interesting.
bark.pass: One, two. One, two. Hello.
bark.bump: That's my strumming arm!
bark.bump: Good tempo, bad aim!
? Quick, give me a word. I'll make you a song on the spot.
- 'Pickup.' > 'Oh, pickup, pickup, you never pick up.' He stops. His eyes fill. That's about my dad, he says. That's REALLY about my dad. > mood++
- 'Rent.' > He sings it for a full minute. By the end, four strangers are humming, and somebody's thrown a five that lands on you. > cash5
- 'Stop.' > It's his best one yet. It ends a bit suddenly. > mood+
? Would you hold up a lighter while I do the slow one?
- Hold up a lighter. > You burn your thumb in the second verse. You don't say anything. Neither of you will ever forget it. > mood++ rep
- I've got a phone. > It's not the same, he says, but he cries anyway. > mood+
- Do the fast one. > The fast one IS the slow one. I just panic. > mood+
? I'll play you for ten bucks. If I get through a whole song, I win.
- Deal. > He shuts his eyes. He takes a breath. Somewhere, a car alarm waits. > bet10
- Here's five to not play. > He takes it. He bows. It's his first paid cancellation, and he's thrilled. > pay5 mood++
- I'll just listen. > Nobody's ever 'just listened'. He forgets all the words. > mood+

@honest 108 | Somebody | Painfully honest | honest | 0
hi: Hello. I crossed the road to avoid you, and then I felt bad.
hi: Hi. I've forgotten who you are, and I'm not going to pretend.
hi: That's a brave jacket. I don't mean it as a compliment. I don't mean it as anything.
hi: Good, somebody to talk to. You weren't my first choice.
am: Morning. I didn't sleep well, and I'm going to tell you why.
night: It's late, and I'd rather be home. But here we both are.
storm: I'm wet and I'm unhappy. How are you? Don't say fine.
dark: I'm scared of the dark. There. I've said it. I'm {n} years old.
tired: You look terrible. I'd want to be told.
smoky: I can smell that. I'm not judging. I am, a bit.
hot: I'll be honest, if they ask me, I'll tell them. So don't tell me anything.
armed: I don't feel safe, and I don't think that you do either.
load: You're going to drop that. I'm only standing here because you're going to drop that.
sore: You hurt me, and I've told everyone. I showed them the bruise. Politely.
fond: I like you more than my {kin}. He knows. I told him.
talk: I told my boss his idea was bad. He asked for feedback. That's how I came to be outside.
talk: I went on a date and said I was nervous, that the food was average, and that I'd like to leave. We're married now.
talk: I was {past}. I wasn't any good at it.
talk: {dog} isn't a good boy. He's a medium boy. We're working on it.
talk: I made {food} for the whole family. Nobody liked it. Including me.
talk: Somebody asked if I had a minute. I had eleven. I told them I'd rather keep them.
talk: I return library books with a note saying which bits I skipped.
talk: I cheated at cards in 1998. I've written to all four of them.
talk: I don't like jazz. I've tried. I went home and apologised to the radio.
talk: The doctor asked how much I drink. I told him. He said most people halve it. I said, 'Should I?'
talk: I said 'nice baby' last week and I've been thinking about it ever since. It was fine. It was a fine baby.
talk: I found a wallet on {street}. I gave it back. I told him the photo was bad.
talk: I'm not good at small talk. This is me trying. How would you say it's going?
talk: I once told a magician. In the middle.
bye: That was okay. I'd do it again, but not today.
bye: I'm leaving now because I've run out of things to say.
tip: I've checked, and I believe it's true. {0}
tip: I'd want to know, so I'm telling you. {0}
sale: I'd like some, and I'm embarrassed about it, and I've got the exact money.
win: I won. I feel guilty. I'm keeping it, but I feel guilty.
lose: That was fair. I didn't enjoy it.
bark.shot: I don't like this at all!
bark.shot: I'm frightened, and I'm leaving!
bark.carry: He doesn't look comfortable.
bark.carry: You should lift with your legs.
bark.down: He's fine. I think. I'm not a doctor.
bark.down: That looks sore.
bark.couch: That's an ugly couch.
bark.couch: You've scratched it already.
bark.horn: That was unnecessary.
bark.horn: I was in the wrong there. Sorry!
bark.pass: Your shoelace is fine. I just looked.
bark.pass: You've got something on your face. It's worry.
bark.pass: I almost said hello.
bark.bump: That hurt a normal amount!
bark.bump: I'm going to think about that all day.
? Can I tell you something about your haircut?
- Go ahead. > It suits you. She's surprised herself. She says it again, a bit louder, to check. > mood++
- Please don't. > Then I won't. But it's going to be in my face, and I can't do anything about that. > mood+
- Can I tell you about yours? > You tell her. She nods all the way through. It's the best talk either of you has had in months. > mood++
? I found five dollars where you were just standing. Is it yours?
- Yes. > She hands it over. She believes you completely, and it'll bother you for days. > cash5 
- No. > You didn't have to say that. She gives it to you for not saying the other thing. She shakes your hand. > cash5 mood++ rep
- It's the street's. > She puts it back exactly where it was and stands guard. She'll be there for a while. > mood+
? Do you think that people like me?
- Yes. > You answered fast. I'll take it. I know what it was, but I'll take it. > mood+
- They trust you. > She turns that over like a coin she's not sure about. Then she puts it in her pocket. > mood++
- They're scared of you. > My {kin} said that. He said it from the other room. > mood+

@gossip 109 | Somebody | Hears everything | gossip | 0
hi: You didn't hear it from me. Have you heard it yet? Come here.
hi: Oh, I know about YOU. Hello! Lovely to meet you!
hi: Quick, stand here and look normal. She's coming out of number {n}.
hi: I've only got twenty minutes, so I'll have to skip my sister.
am: It's not even ten, and there've been two arguments and a goat.
night: At night you can see right into the third floor. I mean, if you looked.
storm: She hung her washing out. In THIS. That's a cry for help.
dark: No lights, but I know every one of them by their cough.
bear: The bear was seen with another bear. I'm not saying anything.
collector: The collector's staying at the motel. Separate beds. ONE of him.
tired: Rough night? Who with? Don't tell me. Tell me.
smoky: Ooh. I'll tell people it was incense.
hot: They've been asking about you! I said you were a dentist!
armed: Is that yours or did you find it at Curtis's? Never mind, I'll say both.
load: That's the Hendersons' couch! What happened to the HENDERSONS?
sore: I told {n} people what you did to me. It gets better every time.
fond: You I'd never talk about. Much.
rich: Somebody said you've come into money. It was me. Is it true?
talk: The woman on {street} got a second mailbox. For WHAT?
talk: My {kin} says he's at the gym. He's got no bag. He's got cologne.
talk: {dog} saw the whole thing. If that dog could talk, I'd be out of a job.
talk: He told everyone he was {past}. I looked it up. He was in the PARKING of it.
talk: She brought {food} to a funeral. And took it home AGAIN.
talk: They've been engaged for {n} years. The ring's got a tan line of its own.
talk: I don't spread rumors. I water them.
talk: He says it's his nephew. That man's got nine nephews, and they've all got the same hat.
talk: New curtains at number twelve. Thick ones. In MAY.
talk: I'm not nosy, I just live near everything.
talk: She waved at the mailman with her whole arm. You don't do that with a bill in your hand.
talk: Somebody's been putting flowers on a parking meter. I've narrowed it down to three.
talk: There's a man who walks a cat. At eleven. On the dot. I've got a chair for it.
talk: I told one person. ONE. She's got a megaphone where her mouth is.
bye: Not a word! Well. Pick your words.
bye: I've got to go, somebody's opening a door.
tip: Now THIS you can repeat. {0}
tip: I've had it from two people who hate each other, so it's solid. {0}
sale: For my sister. It's always for my sister. She's got a very large sister.
sale.after: I'll tell nobody. I'll tell nobody that I bought it from YOU.
win: Oh, wait till I tell everyone! You LOST!
lose: Well, I'll be telling that one differently.
bark.shot: Who was it? WHO WAS IT?
bark.shot: Third floor! I SAID third floor!
bark.carry: Is he dead or married?
bark.carry: I'm telling his wife!
bark.down: I'm calling EVERYONE!
bark.down: That's the one from number nine!
bark.couch: Somebody's getting DIVORCED!
bark.couch: That's not even your couch!
bark.horn: I know that horn! That's a rental!
bark.horn: All right, I saw you!
bark.pass: Don't look now. LOOK now.
bark.pass: Oh, THAT'S who that is.
bark.pass: We were just talking about you.
bark.bump: Well! Everyone's hearing about THAT!
bark.bump: He PUSHED me! You all saw it!
? Trade you. You give me one bit of news and I'll owe you.
- I'm growing something. > Tomatoes? She winks so hard that her hat moves. By noon it's on the other side of the river. > mood++ rep hot
- Curtis is selling candles. > The GUN man? CANDLES? She has to sit down. This'll feed her family for a week. She slips you five dollars. > cash5 mood+
- I don't talk about people. > Ooh, she says, thrilled. What are you HIDING? > mood+
? Is it true about you and the couch?
- Which couch? > She grips your arm. There's more than ONE? > mood++
- It's true. > I KNEW it. I'll make it sound better than it was. That's what I do. > mood+ rep
- No comment. > That's a yes, that's a yes, that's a yes. > mood+
? Somebody told me something terrible about you. Do you want to know who?
- Who? > It was me. I needed a second opinion. > mood+
- What did they say? > That you're nice. She shakes her head. People are cruel. > mood++
- I don't care. > Oh, THAT'S going in as well. > 

@gym 110 | Somebody | In training | gym | 0
hi: Bro. Feel this. No? Next time. It'll be bigger.
hi: Talk to me between sets. That was the set. Go.
hi: Hey, champ! You're walking with your chest closed!
hi: Yo! What do you bench? Emotionally?
am: Rise and GRIND. I've been awake for {n} minutes, and I've done all of them.
night: Muscles grow at night. I can hear them. It's a sort of humming.
storm: Resistance training! Free! From the sky!
dark: Power's out. I've been running next to the fridge to keep it going.
bear: I'd wrestle the bear. I'd lose. But what a pump.
tired: Your body's a temple, bro. Yours is, like, a bus shelter right now.
smoky: That's not pre-workout, is it.
hot: Need to get away? Zigzag, bro. Works the obliques.
armed: You brought a gun to a gun show? He kisses his arm. Sorry. I had to.
load: Yes! YES! Carry it! One more block! ONE MORE BLOCK!
sore: You took me down with no warm-up. We could BOTH have been hurt.
fond: My swole mate! Say it back. Say it back!
talk: I named my abs. There's six. Two of them are {dog}.
talk: I was {past}. No gains in it. None. I looked.
talk: My {kin} says I should read a book. I said 'how heavy'.
talk: I eat {food} for the protein and then cry for the cardio.
talk: Rest day's the hardest day. I just stand there. Growing. Alone.
talk: I tore a shirt on a date. On purpose. She was cold, so I gave her the pieces.
talk: I drink water that's been near other water.
talk: I can't scratch my back. It's a sacrifice. If you've got a second?
talk: I do squats at the bus stop on {street}. The bus stopped stopping.
talk: I looked in the mirror today and asked him to calm down.
talk: They told me I can't lift my way out of my problems. I've got it up to my chest already.
talk: Leg day's not a day. It's a decade.
talk: I opened a jar for a lady in the store, and then the next lady, and that's how I missed my flight.
talk: Pain's just weakness leaving the body. Then it comes back with friends.
bye: Stay strong! Stay regular!
bye: Two more sets of that and you'll be a talker!
tip: Fella told me this mid-plank. You can't lie in a plank. {0}
tip: Locker room news. It's always sweaty but it's always good. {0}
sale: Is there protein in it? I'll put it in the shake. Everything goes in the shake.
win: LIGHT WEIGHT! LIGHT WEIGHT, BABY!
lose: That's fine. Losing's just winning for the other guy's muscles.
bark.shot: Drop and give me COVER!
bark.shot: CARDIO! CARDIO! CARDIO!
bark.carry: Fireman's lift! TEXTBOOK!
bark.carry: Squeeze the glutes!
bark.down: Recovery! Nice!
bark.down: No pain, no... oh, that's pain.
bark.couch: LIGHT WEIGHT!
bark.couch: Don't drag it! LIFT it!
bark.horn: Beep THIS, bro!
bark.horn: I'm RESTING!
bark.pass: Chin up. Literally. You see a bar?
bark.pass: Looking lean!
bark.pass: Hydrate!
bark.bump: You bounced off, bro. Respect.
bark.bump: Nice shoulder! Train the other one!
? Quick. Push-up contest. Right here. Everybody's watching.
- Let's go. > You do six. He does sixty and talks the whole time. At the end he lifts your arm like you've won. People clap. > mood++ rep
- Nobody's watching. > That's what makes it REAL, bro. > mood+
- I've got a bad wrist. > He's got tape on him. He's got so much tape. You walk away with a very well supported wrist. > mood+
? I'll bet you ten I can lift that parking bollard.
- I bet you can't. > He spits on his hands. A dog stops to look. > bet10
- I believe in you. > He puts the bollard down. It wasn't up. He hugs you anyway, and something in your back clicks into the right place. > coffee mood+
- That's city property. > So am I, bro. SO AM I. > 
? Be real with me. Do I look bigger than last week?
- Huge. > He inhales. He keeps on inhaling. You start to worry about the buttons. > mood++
- We've never met. > And you STILL noticed! > mood++
- Smaller. > He sits down on the curb. He starts eating rice out of his pocket. > mood--

@granny 111 | Somebody | Sweet old thing | granny | 0
hi: Hello, dear. You've got your father's walk. I knew a lot of fathers.
hi: Would you help me across? No, not the road. The next bit's a secret.
hi: Such a polite face. We used to use faces like that for the front door.
hi: Come here, lamb, and let me look at your pockets. Sorry. Your buttons.
am: Early bird gets the alibi, dear.
night: I do love an evening stroll. Fewer witnesses. Fewer bicycles, I mean.
storm: Rain's good for footprints. It's good for the garden too.
dark: Oh, lovely. Do you know, I can still do a lock by touch? A bathroom lock. When it's stuck.
collector: That collector fellow. We've met. He was tied to a different chair then.
tired: Go home, dear. A tired person leaves things behind. Gloves. Teeth.
smoky: Oh, I haven't smelled that since Marseille.
hot: Walk beside me, sweetheart. Nobody ever stops a grandson.
armed: Barrel down, pet. And don't call anyone by name while you're holding it.
load: Is it insured? Then drop it, dear.
sore: You tipped me over like a milk bottle. I've got a list, dear. It's not a long list. People come off it.
fond: You remind me of someone I'd have trusted with a car.
talk: My Harold thought I was at bridge for {n} years. We were ON a bridge. Under one.
talk: {dog} was a police dog once. We came to an arrangement.
talk: I told the parish I'd been {past}. They looked so happy that I left it there.
talk: There's a very nice bank in Lisbon. The back wall's thinner than you'd expect.
talk: I make {food} for the new neighbors. You learn such a lot about a hallway while they fetch a plate.
talk: I never drove the car myself, dear. I only said 'now'.
talk: My {kin} asked why I've got four passports. I said I like the photographs.
talk: Knitting's wonderful. You always have two sharp things with you and nobody minds.
talk: They named a cocktail after me in Naples. You're not supposed to light it.
talk: We buried it under a rose bush on {street}. Not a person, dear! Goodness. A person.
talk: I can't open a jam jar these days. A safe, now, that's all in the ear.
talk: The judge was ever so nice. He sends a card.
talk: One doesn't retire, dear. One just stops answering that telephone.
talk: The girls at the choir think I've got such a steady voice. It's from not telling.
bye: Off you pop. If you see a man with a limp, I'm in Spain.
bye: Lovely chat, dear. Wipe that bench for me, would you? Just where I was sitting.
tip: I still get the odd postcard, dear. {0}
tip: One keeps one's ears in, even after one's taken one's teeth out. {0}
sale: How much would it take to calm down a parrot, dear? He's seen something.
win: Beginner's luck, dear. I've been a beginner since 1958.
lose: Take it, dear. I know where you live. I mean that nicely.
bark.shot: Small caliber, dear. Left-handed.
bark.shot: Not again! I'm RETIRED!
bark.carry: Wrap him in a rug, dear, it's far less obvious.
bark.carry: Head first round corners!
bark.down: Is it still warm? I'll fetch a blanket.
bark.down: I didn't touch him this time!
bark.couch: Check it for coins, dear. And microphones.
bark.couch: We got a piano down a fire escape once.
bark.horn: Two short, one long? No. Never mind, dear.
bark.horn: Patience, young man, or I'll note the plate!
bark.pass: Evening, dear. I was at home all day.
bark.pass: Lovely weather for a getaway. For a WALK.
bark.pass: Stand up straight, lamb, you'll look less guilty.
bark.bump: Check your wallet, dear. Habit.
bark.bump: In my day we apologised first.
? If I asked you to pick up a bag from a locker and not look inside, would you look inside?
- No. > Good. Pointless, too, I moved it in 1983. But good. She pops a wrapped sweet into your pocket, and later you find it's a five. > cash5 mood+
- Yes. > An honest one! We always needed one of those. Not for long, but we needed one. > mood++
- What locker? > PERFECT, she says, and pats your face. Just like that. Every time. > mood++ cool
? I've dropped a stitch, dear. Would you hold this end while I look for the police?
- Hold it. > It's eleven metres of scarf, and somewhere in the middle there's a floor plan. She takes it back very smoothly. > mood++
- The police? > The pattern, dear. I said pattern. Didn't I say pattern? > mood+
- Must dash. > They all say that. One of them did it off a roof. > 
? Would you like to buy a raffle ticket? First prize is a car. We don't have it yet.
- One ticket. > She writes your name down in a very good forgery of your own handwriting. You feel watched over. > pay5 mood++ rep
- Whose car? > You choose, dear. That's what makes it a lovely prize. > mood++
- Not today. > Then I'd move yours off this street before Thursday, pet. She squeezes your hand. No reason. > 

@excop 112 | Somebody | Retired, allegedly | excop | 0
hi: Hands. Good. Now the pockets. I'm joking. I'm not.
hi: I clocked you at the corner. You've got a limp on days you're lying.
hi: Name? Don't say it. I'll tell you if it's yours.
hi: Stand in the light. Thank you. Old habit. It kept me alive and divorced.
am: I do my rounds at seven. I've been retired for {n} years. I do my rounds at seven.
night: Two exits, one streetlight, and you. I'm counting you twice.
storm: Rain washes away evidence. Mine as well, luckily.
dark: Don't move. I know where everybody was BEFORE the lights went out.
crate: Crates don't fall. Crates are encouraged.
bear: I interviewed the bear. He wants a lawyer.
tired: You've been up all night. So where were you? Just yes or no.
smoky: I'm going to stand upwind and remember who I used to be.
hot: You're warm, kid. You're all over the scanner. Wear a different walk.
armed: Slowly. SLOWLY. Good. Now tell me why the safety's off, or was that the plan?
load: Whose couch? Don't look at him. Look at me. Whose couch?
sore: You dropped me. Nobody's dropped me since the Ferry Street job. I've started a folder.
fond: You check out. I checked twice. I checked your neighbors.
talk: I solved {n} cases. Eleven of them were the same guy. He liked me.
talk: {dog} washed out of the K9 unit. He kept confessing.
talk: My {kin} invited me to dinner. I asked what he wanted. He said dinner. Nobody just wants dinner.
talk: I was undercover as {past} for two years. I got promoted.
talk: You see that van? It's a florist. Since WHEN does a florist need tires?
talk: I sit with my back to the wall. It's my own kitchen. The wall's fine.
talk: Everybody's guilty of something. My mailman's guilty of Thursdays.
talk: I ate {food} on a stakeout once. That was the real crime scene.
talk: I dust my own fridge for prints. It's me. It's always me. I'm still disappointed.
talk: My wife said I never talk about my feelings. I said, who's asking.
talk: They gave me a gold watch when I left. It runs four minutes slow. That's four minutes somebody's got.
talk: I read a detective novel. I arrested the author's logic.
talk: That jogger's gone past twice. Nobody likes running twice.
talk: I don't sleep. I close my case and my eyes, and one of them reopens.
bye: You're free to go. Don't leave town. Those are just words, I like saying them.
bye: I'll be right here. Whatever you do next, I'll be right here.
tip: An informant. He's my barber. {0}
tip: I'm giving you this so that I can see who else shows up. {0}
sale.never: He looks at the bag. He looks at you. He puts on a pair of glasses very slowly. Son, he says, I'm going to count to three, and I've already done two.
sale.never: You just offered THAT to ME? I've got a whistle at home for this. I'm going home to get it.
win: You blinked. You blinked right before the coin did.
lose: I'll be keeping that coin. For the lab.
bark.shot: SHOTS FIRED! I KNEW it! I KNEW it!
bark.shot: Nobody move! I'm retired!
bark.carry: Put him down and show me the receipt!
bark.carry: That's a 10-54! Or it's a birthday!
bark.down: Nobody touch the chalk! Has anyone got chalk?
bark.down: Don't move him! Where were YOU?
bark.couch: That couch matches a description!
bark.couch: I'm going to need to see inside those cushions.
bark.horn: Plate's noted! It's all noted!
bark.horn: Disturbing the peace! And ME!
bark.pass: Mm-hm. Fourteen seconds. Same as yesterday.
bark.pass: I see you seeing me.
bark.bump: Contact! CONTACT!
bark.bump: That's assault. That's nearly assault.
bark.pass: Nice shoes. New? Since when?
? One question, off the record. Where were you on the night of the fourth?
- Moving a couch. > He flips through a notebook. He stops. So THAT was the noise. He tears the page out and eats it. You're clear. > cool mood+
- Which fourth? > That's what an innocent person would say. That's ALSO what a lawyer would say. He's sweating. > mood+
- With you. > He goes completely white. Then who was in my kitchen? > mood++
? Hold this magnifying glass and tell me what you see on the ground there.
- An ant. > Carrying what? A crumb. From WHERE? You're both on your knees for ten minutes. It's a bakery. You've cracked it. > mood++ rep
- A crime. > His whole face softens. You've got the gift, kid. It ruins your life, but you've got it. > mood++
- The ground. > And that's how they get you. > 
? Do me a favor. Walk to that corner and back, natural as you can.
- Do it. > You've never walked worse. He watches with tears in his eyes. Rookie, he whispers. > mood+
- You first. > He sets off. He does a full perimeter. You won't see him for some time. > mood+
- No. > Good instinct. That corner's not safe. He won't tell you why. > mood+

@romantic 113 | Somebody | Hopelessly in love | romantic | 0
hi: Oh! For a second I thought that you were her. You've got the same elbows.
hi: Do you believe in fate? I believe in the number nine bus. She was on it.
hi: Hello. Don't mind the flowers. They're for whoever turns up.
hi: Your shadow and mine just held hands. I'm only reporting it.
am: Morning light! It makes everyone look like they've been forgiven.
night: Look at that moon, and nobody's paying it a thing.
storm: Kiss somebody in this! Not me. Well. Not me first.
dark: Candles in every window. The town's finally on a date.
tired: You were up all night. Oh, who IS it?
smoky: There's a haze around you, like in a film where somebody's about to leave.
hot: Running from the law! For love? Say it's for love.
armed: You'll frighten the violins.
load: You're moving in together! ...It's only a couch? It's never only a couch.
sore: You pushed me down. I've been pushed away by better, and slower.
fond: I wrote about you in my diary. It's a list. You're under 'maybe there's hope'.
talk: I fell in love on {street} on Tuesday. She was asking for directions. I gave her the long way.
talk: {dog} chose my last girlfriend. He's got better taste than me. He left with her.
talk: I used to be {past}. I met my first wife that way. Under a tarp.
talk: I sent {food} to the wrong apartment. We've been together for {n} weeks.
talk: My {kin} says I love too easily. I said that he looked beautiful when he was angry.
talk: I've proposed four times. Three yeses. One bus driver.
talk: The best word in any language is 'stay'. The second best is 'sandwich'.
talk: I kept her umbrella for a year. I left it out in the rain once so it'd feel something.
talk: A woman sneezed, and I said 'bless you' so sincerely that we both had to sit down.
talk: You can't rush love. I know. I've been given two tickets for it.
talk: I wrote a poem on a parking ticket and paid it with a tear.
talk: I love the smell of a hardware store. That's not romantic. It's just true.
talk: She said it's not you, it's me. I said I love that about you.
talk: I don't collect stamps. I collect goodbyes. I've got a very rare one from Ohio.
bye: Parting is... wait, I had it. Sweet something.
bye: Go! Before I follow you! With my eyes! Only with my eyes!
tip: A florist told me, and florists know before anybody. {0}
tip: I heard it on a bench made for two. {0}
sale: Is it romantic? Do we share it? Not you and me. Me and the person I'll meet because of it.
win: I'd trade it all for one dance. I'm keeping it, though.
lose: Unlucky at coins. You know what that means. Oh, you KNOW what that means.
bark.shot: My HEART! No. Still there.
bark.shot: Save the women! And me!
bark.carry: Over the threshold! Congratulations!
bark.carry: Hold him like you mean it!
bark.down: Kiss him! That's how it works!
bark.down: He's fallen for somebody.
bark.couch: They're moving in together!
bark.couch: A love seat! Is it? It could be!
bark.horn: She's waiting for you, isn't she!
bark.horn: Honk if you're lonely! Oh.
bark.pass: Those eyes. No, not yours. Well, yours too.
bark.pass: Tell them. Whoever it is. Tell them today.
bark.pass: Sigh. I say it out loud now. Sigh.
bark.bump: We TOUCHED. Did you feel that?
bark.bump: Is this how it starts?
? I'm writing to somebody I met for eleven seconds. Dear blank. How do I start?
- 'You left your glove.' > Did she? No. But she'll check. SHE'LL CHECK. He runs in a small circle, and then he hugs you. > mood++
- 'Who are you?' > That's what she'll say. We'll have that in common already. > mood+
- Don't. > He folds it into a boat instead. There's a puddle. It's still a bit too much. > mood-
? Pretend you're her. I'll practise. Hello.
- 'Hello.' > He forgets everything. He tells you that you've got nice weather. He's going to need more practice, but his ears are glowing. > mood++
- 'I'm married.' > To WHOM, he cries, and three people turn round. > mood+
- 'New phone, who's this?' > She'd NEVER. ...She might. > mood+
? Give a flower to the next person you see. Will you? I've got too many. I was told eight o'clock.
- Give me the flower. > You give it back to him. It takes a second. Then he can't speak, and neither can you, and a bus goes by. > mood++ rep
- She's not coming. > It was yesterday's eight o'clock, he says. I'm being realistic. I brought fewer. > mood+
- I'll sell them. > He gives you the whole bunch. Somebody should be holding them. You get five dollars at the corner and feel strange about it. > cash5

@dog 114 | Somebody | Dog person | dog | 0
hi: Have you met {dog}? You haven't met {dog}. He's not here. Imagine him.
hi: You smell of a dog. Whose? How old? What's he LIKE?
hi: Hi! Sorry about the hair. It's {dog}'s. It's always {dog}'s.
hi: You're about as tall as four {dog}s.
am: {dog} got me up at five. He wanted to show me a leaf.
night: {dog}'s asleep by now. I rang home and listened.
storm: {dog} doesn't believe in rain. He goes out, comes back, and looks at me like I did it.
dark: {dog} isn't scared of the dark. He IS the dark. He's black, with a white foot.
bear: {dog} would've been friends with that bear. He'd have been in charge.
tired: You should do what {dog} does. Turn round three times and drop.
smoky: {dog}'d sneeze at you. He's got a very moral nose.
hot: {dog} met a police dog. They've got a group.
armed: {dog} doesn't like bangs. If {dog} were here, he'd be behind me, being brave.
load: {dog} moved a couch once. It took him two years and he ate it.
sore: You knocked me down. If {dog} had been here, he'd have licked your hand and THOUGHT about it.
fond: I told {dog} about you. He put his ears up. BOTH of them.
talk: {dog}'s afraid of balloons, brooms, and one specific chair.
talk: I've got {n} photos of {dog} asleep. This one's number four. Look at his chin.
talk: {dog} once ate {food}, wrapper, plate and all. Slept like a king.
talk: My {kin} said 'it's only a dog'. We don't have a {kin} any more.
talk: {dog} knows three words. 'Walk', 'no' and 'Denise'. I don't know a Denise.
talk: Before {dog} I was {past}. Now I'm {dog}'s.
talk: He's got his own chair. He's got my chair. I've got the box it came in.
talk: The vet asked who's a good boy, and he put his paw UP.
talk: {dog} barks at the television when somebody lies. We can't watch the news.
talk: We did a dog show on {street}. He came third. There were two dogs.
talk: I made him a birthday cake. He invited nobody. He knows who he is.
talk: He runs in his sleep. I like to think I'm there.
talk: Somebody asked if I've got kids. I showed them his teeth.
talk: {dog} brings me one shoe every morning. Never mine.
bye: I'll tell {dog} you said hi. You did say hi, didn't you?
bye: I've got to go. It's nearly four. He KNOWS when it's four.
tip: {dog} pulled me right past it this morning. {0}
tip: You hear a lot at the dog park. Mostly names. But also this. {0}
sale: It's not for {dog}. He's calm. It's for me. He says I'm tense.
win: This goes straight on cheese. Not for me.
lose: That was {dog}'s cheese money. It's fine. I'll explain it to him. It's FINE.
bark.shot: {dog} would HATE this!
bark.shot: Think of the DOGS!
bark.carry: I carry {dog} like that!
bark.carry: Support his belly!
bark.down: Aw, he wants his tummy rubbed.
bark.down: Play dead! Good boy! ...Sir?
bark.couch: {dog}'s got one just like it! Had!
bark.couch: No shoes on that! Paws are fine!
bark.horn: Don't bark back. Don't bark back. WOOF. Sorry.
bark.horn: You've upset every dog on this street!
bark.pass: Good boy. Sorry. Habit.
bark.pass: You walk like a greyhound.
bark.bump: Down! DOWN! Sorry. Habit.
bark.bump: {dog} says excuse me when he does that!
bark.pass: Has anybody seen a small grey sock? It's not for me.
? Can I show you a picture of {dog}?
- Yes. > It's a wallet. There's no money in it. There are only pictures. He goes through all of them. Somewhere around number thirty, you start to love {dog} too. > mood++
- How many are there? > He laughs. He doesn't answer. He sits down so that you'll be comfortable. > mood+
- I'm allergic. > To his FACE? > mood-
? If {dog} could say one thing to you, what do you think it'd be?
- 'Feed me.' > That's his voice. That's EXACTLY his voice. Do it again. Do it again, please. > mood++
- 'Who's Denise?' > The two of you stare at each other. It gets a bit cold. > mood++
- 'Woof.' > He'd never be that vague. > mood+
? I found a dog biscuit in my coat. It's one of the good ones. Do you want half?
- Take half. > It's honestly not bad. He's never been prouder of anyone who wasn't {dog}. It wakes you right up. > coffee mood+
- Save it for {dog}. > His lip goes. You didn't have to say that, he says. You didn't have to, and you did. > mood++
- Is it safe? > For a dog it's delicious. For you it's character. > mood+

@gambler 115 | Somebody | Feeling lucky | gambler | 0
hi: Don't move! I've got two dollars on you not moving. Ah, well.
hi: Red shoes or brown shoes, next person round the corner. Quick. Quick!
hi: You're lucky. I can see it. It's on your left shoulder. Don't brush it off.
hi: I had a feeling somebody would talk to me. That's eleven today. Nine were wrong.
am: Fresh day, fresh odds. Yesterday doesn't count. I've checked with everyone I owe.
night: Night's when the tables warm up. And the people I owe.
storm: Ten says lightning hits that antenna. Come on. COME ON.
dark: Blackout pays six to one. I had LAST Tuesday.
bear: I've got five on the bear.
collector: That collector plays big and doesn't blink. I love him. I'd like to be adopted.
tired: Even money you're asleep by eight.
smoky: Never bet stoned. I once bet on a horse because it 'understood' me.
hot: They're closing in on you at two to one. I'd run on the odds.
armed: That's a hell of a poker face you've got in your hand.
load: Five bucks says it falls before the corner. No offense. Make it ten.
sore: You put me down like a bad hand.
fond: Every time I meet you I win. Twice. Out of nine. That's REALLY good.
talk: I lost my car in a game of cards. I won it back. Then I remembered it wasn't mine.
talk: I had a system. It was foolproof. I hadn't planned for me.
talk: {dog} picks the horses. He sat on number four. We lost, but he was SURE.
talk: I used to be {past}. I bet my boss I'd never quit.
talk: My {kin} doesn't lend me money any more. I respect that. I bet him he would.
talk: I bet a man {n} dollars that I could eat {food} in under a minute. I'd do anything to have not been able to.
talk: The secret's to stop while you're ahead. I've never been there, but I hear it's lovely.
talk: Lucky Gull gave me a free drink. I worked it out. It cost me four hundred dollars.
talk: I'm not superstitious. That's bad luck.
talk: I play the same numbers every week. They know me now. They stay away.
talk: I've got a horseshoe, a rabbit's foot and a clover. I've also got a cold.
talk: I won a goose once. You can't un-win a goose.
talk: Every coin's got two sides. I owe money on both.
talk: Somebody on {street} is running a snail race. It's been going since Monday. I can't leave town.
bye: Bet you don't look back. Ha! Pay up.
bye: Off to change my luck. It's round the corner. It's always round the corner.
tip: Sure thing. And I say that every time, but THIS time. {0}
tip: Got it from a jockey. A small one, even for them. {0}
sale: Double or nothing? No? Straight sale? Where's the ROMANCE in that?
win: YES! That's rent! That's not rent. That's a START on rent!
lose: Again. Go again. One more. No? You're strong. I hate it.
bark.shot: I had blanks! Five bucks on blanks!
bark.shot: That's two to one we all die!
bark.carry: Ten says he drops him!
bark.carry: Who had 'shoulder'? Who had SHOULDER?
bark.down: He gets up in five! Four! Three!
bark.down: I had him standing. Damn.
bark.couch: Three to one on the couch!
bark.couch: Corner! It'll fall at the corner!
bark.horn: That's his third! I win!
bark.horn: Photo finish!
bark.pass: Left foot first. That's two bucks.
bark.pass: Odd number of buttons. Knew it.
bark.pass: Red car next. Red car. Come ON, red.
bark.bump: Ha! I had you going LEFT!
bark.bump: That's five bucks. I bet on contact.
? Heads or tails. Ten bucks. I've got a really good feeling, and I never have those.
- Heads. > He kisses the coin. You wish that he hadn't. > bet10
- Twenty. > His hands shake. He looks ten years younger, and it doesn't suit him. > bet20
- Go home. > You sound like my mother. She's up three hundred, by the way. > mood+
? I owe a guy fifty. I've got forty-five and a hat. What do I do?
- Give him the hat. > It's a good hat. He puts it on you to check, and you look like money. You're BOTH convinced. He gives you the five for the idea. > cash5 mood+
- Here's five. > He looks at the bill. He looks at the casino. He looks at the bill. He walks AWAY from the casino. You've no idea what that cost him. > pay5 mood++ rep
- Bet the forty-five. > That's what the hat said. > mood+
? Pick a number between one and ten. Don't tell me.
- Seven. > I said DON'T tell me! It was seven, though. It was SEVEN! He runs off to tell somebody. > mood++
- Okay. > He stares at you for a long time. Is it still there? Good. Hold on to it. > mood+
- Eleven. > He's never seen a player like you. > mood+

@tourist 116 | Somebody | On vacation | tourist | 0
hi: Hello! Excuse me! Are you a local? Can I take a picture of you being one?
hi: We're looking for the old town! Is this it? How old is it?
hi: Oh, this is SO authentic. Is that rust real?
hi: Hi! We're on day two! We've done the pier! We've done the pier twice!
am: The breakfast buffet closes at nine! We've got {food} in a napkin!
night: Is it safe here at night? It looks so REAL.
storm: The brochure said 'fresh'. It did say 'fresh'.
dark: Is this the light show? When does it start?
bear: There's a BEAR! Is it included?
tired: Jet lag, right? Where are you in from? Oh. Oh, you live here.
smoky: Ooh, is that a local spice?
hot: The police here are so friendly! They asked me all about YOU!
armed: Is that part of the tour? Honey! HONEY! Get the camera!
load: Is that a local tradition? Do you carry it all the way? Can we clap?
sore: You're the one from the 'street theater'. My hip still hurts. Four stars.
fond: Our favorite local! We've got you as our screensaver!
talk: My {kin} said don't go to Pinebay. He'd never heard of it. That's why we came!
talk: We went to a museum on {street}. It was a laundromat. LOVELY people.
talk: We left {dog} at home with a sitter. We've called {n} times. He's stopped answering.
talk: I bought a genuine local hat. Everybody else who's got one is from my hotel.
talk: Back home I'm {past}. Here I'm just somebody with sunburn!
talk: The guidebook gives your parking lot three stars!
talk: We asked for the chef's special. He came out and sang. I think he just needed to.
talk: Is the sea always on this side?
talk: I've got a phrasebook. It's for a different country. I'm getting a lot out of it.
talk: I haven't stopped walking since Thursday. I think I may be running from something.
talk: Our motel's got a man who types all night! It's like sleeping inside a novel!
talk: We posted a card home. In a bin, it turned out. A beautiful bin.
talk: I took {n} pictures today. Forty are my thumb. It's got a tan.
talk: Someone sold us a boat tour. We've been sitting in his boat for an hour. In his garage.
bye: Thank you! Goodbye! How do you say goodbye here? 'Bye'? Charming!
bye: We'll put you in the album!
tip: Our guide told us this, and he's got an umbrella and everything! {0}
tip: It's not in the guidebook, so it must be good! {0}
sale: Is it a souvenir? Will they let me take it on the plane? No? Then I'd better finish it.
win: I won! At real gambling! With a real local!
lose: It's all part of the experience! How much is that in my money? Oh. OH.
bark.shot: Is this the reenactment?
bark.shot: This wasn't in the BROCHURE!
bark.carry: Look, a local wedding!
bark.carry: Get a picture! Get a PICTURE!
bark.down: Is he a statue? He's so good!
bark.down: Put a coin in his hat!
bark.couch: They bring their own seats! How clever!
bark.couch: Is it a parade?
bark.horn: They're saying hello! HELLO!
bark.horn: Everyone's so FRIENDLY here!
bark.pass: Is this the queue for something?
bark.pass: Smile! Click! Lovely.
bark.pass: Excuse me, is that a real pigeon?
bark.bump: Oh! A local bumped me! Did you film it?
bark.bump: Is that a greeting here?
? Would you take a picture of us? Just press the big one.
- Take a nice one. > It's the best picture they've ever had. They're both looking at you like you're the holiday. They press five dollars on you. > cash5 mood+
- Cut off their heads. > Oh, it's ARTISTIC! Honey, look, it's artistic! > mood+
- Run off with it. > You don't get far. They're delighted. They think it's a game. They've got you on video. > mood- hot
? What's the one thing that we absolutely have to see here?
- The accordion at Pine Street Pawn. > They write it down. In a week, they'll own it, and nobody at their home will ever sleep on a Sunday again. > mood++ rep
- The sea. > We've seen the sea. Is there another one? > mood+
- The airport. > Ha ha! He translates it for his wife. Nobody laughs. > mood-
? Is it true that you all know each other?
- We're all cousins. > They hug you. BOTH of them. They hug the next person, too. That one isn't ready for it. > mood++
- I don't know anyone. > Then we'll be your friends! It's as simple as that, apparently. You've got a postcard coming. > mood++
- Who told you that? > A woman by the bank. She told us a LOT. > mood+

@normal 117 | Somebody | Out for a walk | normal | 0
hi: Hi there. Nice day, more or less.
hi: Oh, hello. I was miles away. I was at the supermarket.
hi: Morning. Afternoon. One of those.
hi: Hey. Do I know you, or have I just seen you carrying things?
am: Coffee first. Then I'm a person.
night: I should be home. I just wanted five minutes where nobody asks me where the scissors are.
storm: I left the windows open. All of them. Of course I did.
dark: There goes the freezer. We're having everything for dinner.
bear: There's a bear, and I still have to go to work tomorrow. That's what gets me.
tired: You look like I feel on a Sunday night.
smoky: I had a wild year once. It was about two weeks, really.
hot: I don't want any trouble. I've got a casserole in.
armed: Okay. Okay. I'm just going to look at this shop window for a bit.
load: You need somebody on the other end of that. I'd offer, but I've got a thing with my back.
sore: You knocked me over last time. I'd bought eggs.
fond: Oh, good, it's you. You're one of the easy ones.
talk: My {kin} is staying with us. 'For the weekend.' It's been {n} days.
talk: I got up to do something and now I'm outside. It'll come to me.
talk: {dog} needs his nails done. He's made it into a whole thing.
talk: I fixed the tap. Now the other tap's doing it.
talk: I was {past} until the baby came. Now I'm a taxi.
talk: We had {food} again. Nobody said anything. That's marriage.
talk: I've been meaning to call my sister. Since spring.
talk: There's a sale at the hardware store. I bought a drill. We rent.
talk: I made a list this morning. First thing on it was 'make a list'. So that's going well.
talk: They're putting in a new bench on {street}. I'm more excited than I'd like to be.
talk: I hold the door for people who are too far away, and then they have to run. I can't stop.
talk: I found a grey hair in my eyebrow. That's a new country for me.
talk: The kids want a snake. I want a shed. We're in talks.
talk: I said 'love you' to my dentist on the phone. He said it back. We haven't spoken since.
bye: Anyway. I'd better.
bye: Right. Scissors. That was it.
tip: I don't know if it's any use, but my neighbor said this. {0}
tip: I read it on the board at the laundromat. {0}
sale: Oh. Oh, wow. Okay. Does it... is there a small one? For somebody with work tomorrow?
win: I won! I never win. I'm going to buy the good butter.
lose: That's fair. That was my wild thing for the month.
bark.shot: Nope! Not today!
bark.shot: Get DOWN! Mind the eggs!
bark.carry: Is he all right?
bark.carry: That's a good friend, that.
bark.down: Should we call someone?
bark.down: Happens to the best of us.
bark.couch: We had that couch!
bark.couch: Pivot! No, the other way!
bark.horn: All right, all right!
bark.horn: Was that for me?
bark.pass: Morning.
bark.pass: Milk, eggs, tape. Milk, eggs, tape.
bark.pass: Nice out, isn't it.
bark.bump: Oh! Sorry. Wait, no, YOU sorry.
bark.bump: Hey, watch it, I've got eggs.
? Do you ever just want to get in the car and keep driving?
- Every day. > You both look at the pickup for a bit. Then she laughs and picks up her bags, a bit lighter than before. > mood++
- I do. For work. > And does it help? She really wants to know. > mood+
- I'd run out of gas. > That's the thing, isn't it. Somebody's always got to pay for the gas. > mood+
? You move things for people, don't you? We've got a wardrobe that's been in the hall for a year.
- I'll have a look. > She writes the number on the back of a receipt. Check your phone for work, she says. People here ask around for someone like you. > mood+ rep
- A YEAR? > We hang coats on it. We say hello to it. It's basically family now. > mood+
- Just leave it. > Don't you dare say that near my husband. > mood+
? Somebody gave me this pack of cigarettes and I quit in March. Take it. Please. Take it now.
- Give it here. > She lets go one finger at a time. That's the hardest thing I've done all week, she says, and she looks taller. > smokes mood+
- March is a long time. > It's nine months, two weeks and a day. She puts it into the bin herself and dusts her hands. > mood++
- One won't hurt. > That's what I said in February. > mood-

@night 118 | Somebody | Night person | night | 0
hi: Not so loud. It's still technically morning for me.
hi: You're bright. Can you turn that down?
hi: We should keep meeting like this. In the dark. Without names.
hi: I came out for milk on Friday.
am: Why's everybody so UP?
night: There you are, night. I've been waiting for you all day.
storm: That's more like it. The sky's finally wearing black.
dark: Shh. Listen. No fridges. The whole city's holding its breath.
bear: He's only out because it's quiet. I get it. I really get it.
tired: You're on hour three of day two. That's when the walls get interesting.
smoky: You brought your own fog. Classy.
hot: Third alley, second door, don't knock. I didn't say anything.
armed: You're not the scariest thing out here at four, sweetheart. That's the seagull.
load: Two in the morning's the time for moving a couch. Nobody asks. Everybody wonders.
sore: You knocked me flat in broad daylight. That's what bothered me. The daylight.
fond: You, I don't mind. You've got a two a.m. kind of face.
talk: I had breakfast at midnight, {food} at four and regret at seven.
talk: {dog} and I walk at three. We nod at the baker. The baker nods at the moon.
talk: My {kin} thinks I'm {past}. I let him. It's easier than 'awake'.
talk: The streetlight on {street} flickers {n} times and then stops. It's resting its eyes. We talk.
talk: A man was dancing in the empty laundromat last night. I didn't clap. He knew.
talk: You haven't lived until you've heard a vending machine give up.
talk: Everyone's window tells you something. Blue's a television. Yellow's a fight.
talk: I like the hour when it's too late for bars and too early for bread.
talk: I saw a fox at the crosswalk. He waited for green.
talk: The sun's got a very pushy personality.
talk: I once met myself coming home. We didn't speak.
talk: I sleep like a baby. All day, and I wake up crying.
talk: There's a radio station that only comes in at 3:40. It's one man. He reads out bus times.
talk: Dawn's just the night giving up. I never do.
bye: See you in the dark.
bye: Go home before the birds start. They tell everyone.
tip: Things get said after midnight. {0}
tip: The night porter owes me for a sandwich, so. {0}
sale: You see, THIS is why I don't go out in the daytime. How much?
sale: Something for the four a.m. thoughts? I've only got the one thought, but it's loud.
win: Luck's a night animal. Like me.
lose: Easy come, easy gone. Easy dark.
bark.shot: Too LOUD! It's only NINE!
bark.shot: I was having such a nice quiet life.
bark.carry: I've gone home like that.
bark.carry: Anybody I know?
bark.down: He's got the best seat for the stars.
bark.down: Shh. Let him.
bark.couch: Now I've seen everything. Twice.
bark.couch: Keep going. I never saw you.
bark.horn: People are trying to not sleep!
bark.horn: Hush, you metal goose.
bark.pass: Mind the light.
bark.pass: You're up late. Or early. Or both.
bark.pass: Follow the cat. He knows a way.
bark.bump: Careful. I'm mostly shadow.
bark.bump: Too close. Too bright. Too much.
? What do YOU do when you can't sleep?
- Count my money. > Does it help? You both think about that, and then you both know the answer. > mood+
- Drive around. > That's you? With the one headlight a bit low? She's watched you go past for weeks. She used to wave. > mood++
- I sleep fine. > Must be nice, she says, like someone looking at a boat in a shop window. > mood+
? There's a place that only sells coffee between three and four. Want to know where it is?
- Tell me. > She doesn't tell you. She's got one with her. It's still hot. You don't ask. > coffee mood+
- Is it legal? > It's coffee. It's just shy. > mood+
- I'm good. > You ARE good. That's what's wrong with you. > 
? Look up. What do you see?
- Stars. > Good. That one's a plane, though. She points out four more. They're all planes. It's still nice. > mood++
- Wires. > A person who sees the wires. She takes a cigarette from behind her ear and gives it to you, like a medal. > smokes
- My problems. > They're up there too. Third from the left. Mine's the bright one. > mood++
";
}
