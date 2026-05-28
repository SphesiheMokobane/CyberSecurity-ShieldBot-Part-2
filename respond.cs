using System.Collections;

namespace demo
{//start of namespace
    public class respond
    {//strart of class 
        public respond( ArrayList reply  , ArrayList ignore  )
        {//start of constructor

            answers(reply); // call the method to store the list of answers 
            words(ignore); // call the method to store the list of words to ignore


        }//end of constructor

        //method to store the list of words
        private void words(ArrayList ignoring)
        {//start of list method

         //ignoring questions
            ignoring.Add("a");
            ignoring.Add("about");
            ignoring.Add("above");
            ignoring.Add("across");
            ignoring.Add("after");
            ignoring.Add("afterwards");
            ignoring.Add("again");
            ignoring.Add("against");
            ignoring.Add("all");
            ignoring.Add("almost");
            ignoring.Add("alone");
            ignoring.Add("along");
            ignoring.Add("already");
            ignoring.Add("also");
            ignoring.Add("although");
            ignoring.Add("always");
            ignoring.Add("am");
            ignoring.Add("among");
            ignoring.Add("amongst");
            ignoring.Add("amount");
            ignoring.Add("an");
            ignoring.Add("and");
            ignoring.Add("another");
            ignoring.Add("any");
            ignoring.Add("anyhow");
            ignoring.Add("anyone");
            ignoring.Add("anything");
            ignoring.Add("anyway");
            ignoring.Add("anywhere");
            ignoring.Add("are");
            ignoring.Add("around");
            ignoring.Add("as");
            ignoring.Add("at");
            ignoring.Add("back");
            ignoring.Add("be");
            ignoring.Add("became");
            ignoring.Add("because");
            ignoring.Add("become");
            ignoring.Add("becomes");
            ignoring.Add("becoming");
            ignoring.Add("been");
            ignoring.Add("before");
            ignoring.Add("beforehand");
            ignoring.Add("behind");
            ignoring.Add("being");
            ignoring.Add("below");
            ignoring.Add("beside");
            ignoring.Add("besides");
            ignoring.Add("between");
            ignoring.Add("beyond");
            ignoring.Add("both");
            ignoring.Add("but");
            ignoring.Add("by");
            ignoring.Add("can");
            ignoring.Add("cannot");
            ignoring.Add("could");
            ignoring.Add("did");
            ignoring.Add("do");
            ignoring.Add("does");
            ignoring.Add("doing");
            ignoring.Add("done");
            ignoring.Add("down");
            ignoring.Add("during");
            ignoring.Add("each");
            ignoring.Add("either");
            ignoring.Add("else");
            ignoring.Add("elsewhere");
            ignoring.Add("enough");
            ignoring.Add("etc");
            ignoring.Add("even");
            ignoring.Add("ever");
            ignoring.Add("every");
            ignoring.Add("everyone");
            ignoring.Add("everything");
            ignoring.Add("everywhere");
            ignoring.Add("except");
            ignoring.Add("few");
            ignoring.Add("first");
            ignoring.Add("for");
            ignoring.Add("former");
            ignoring.Add("formerly");
            ignoring.Add("from");
            ignoring.Add("further");
            ignoring.Add("had");
            ignoring.Add("has");
            ignoring.Add("have");
            ignoring.Add("having");
            ignoring.Add("he");
            ignoring.Add("hence");
            ignoring.Add("her");
            ignoring.Add("here");
            ignoring.Add("hereafter");
            ignoring.Add("hereby");
            ignoring.Add("herein");
            ignoring.Add("hereupon");
            ignoring.Add("hers");
            ignoring.Add("herself");
            ignoring.Add("him");
            ignoring.Add("himself");
            ignoring.Add("his");
            ignoring.Add("how");
            ignoring.Add("however");
            ignoring.Add("i");
            ignoring.Add("if");
            ignoring.Add("in");
            ignoring.Add("indeed");
            ignoring.Add("inside");
            ignoring.Add("instead");
            ignoring.Add("into");
            ignoring.Add("is");
            ignoring.Add("it");
            ignoring.Add("its");
            ignoring.Add("itself");
            ignoring.Add("last");
            ignoring.Add("later");
            ignoring.Add("latter");
            ignoring.Add("latterly");
            ignoring.Add("least");
            ignoring.Add("less");
            ignoring.Add("lot");
            ignoring.Add("many");
            ignoring.Add("may");
            ignoring.Add("me");
            ignoring.Add("meanwhile");
            ignoring.Add("might");
            ignoring.Add("more");
            ignoring.Add("moreover");
            ignoring.Add("most");
            ignoring.Add("mostly");
            ignoring.Add("much");
            ignoring.Add("must");
            ignoring.Add("my");
            ignoring.Add("myself");
            ignoring.Add("name");
            ignoring.Add("namely");
            ignoring.Add("neither");
            ignoring.Add("never");
            ignoring.Add("nevertheless");
            ignoring.Add("next");
            ignoring.Add("no");
            ignoring.Add("nobody");
            ignoring.Add("none");
            ignoring.Add("noone");
            ignoring.Add("nor");
            ignoring.Add("not");
            ignoring.Add("nothing");
            ignoring.Add("now");
            ignoring.Add("nowhere");
            ignoring.Add("of");
            ignoring.Add("off");
            ignoring.Add("often");
            ignoring.Add("on");
            ignoring.Add("once");
            ignoring.Add("one");
            ignoring.Add("only");
            ignoring.Add("or");
            ignoring.Add("other");
            ignoring.Add("others");
            ignoring.Add("otherwise");
            ignoring.Add("ought");
            ignoring.Add("our");
            ignoring.Add("ours");
            ignoring.Add("ourselves");
            ignoring.Add("out");
            ignoring.Add("outside");
            ignoring.Add("over");
            ignoring.Add("own");
            ignoring.Add("part");
            ignoring.Add("per");
            ignoring.Add("perhaps");
            ignoring.Add("please");
            ignoring.Add("put");
            ignoring.Add("rather");
            ignoring.Add("re");
            ignoring.Add("same");
            ignoring.Add("see");
            ignoring.Add("seem");
            ignoring.Add("seemed");
            ignoring.Add("seeming");
            ignoring.Add("seems");
            ignoring.Add("several");
            ignoring.Add("she");
            ignoring.Add("should");
            ignoring.Add("show");
            ignoring.Add("side");
            ignoring.Add("since");
            ignoring.Add("so");
            ignoring.Add("some");
            ignoring.Add("somehow");
            ignoring.Add("someone");
            ignoring.Add("something");
            ignoring.Add("sometime");
            ignoring.Add("sometimes");
            ignoring.Add("somewhere");
            ignoring.Add("still");
            ignoring.Add("such");
            ignoring.Add("take");
            ignoring.Add("than");
            ignoring.Add("that");
            ignoring.Add("the");
            ignoring.Add("their");
            ignoring.Add("theirs");
            ignoring.Add("them");
            ignoring.Add("themselves");
            ignoring.Add("then");
            ignoring.Add("thence");
            ignoring.Add("there");
            ignoring.Add("thereafter");
            ignoring.Add("thereby");
            ignoring.Add("therefore");
            ignoring.Add("therein");
            ignoring.Add("thereupon");
            ignoring.Add("these");
            ignoring.Add("they");
            ignoring.Add("this");
            ignoring.Add("those");
            ignoring.Add("though");
            ignoring.Add("through");
            ignoring.Add("throughout");
            ignoring.Add("thru");
            ignoring.Add("thus");
            ignoring.Add("to");
            ignoring.Add("together");
            ignoring.Add("too");
            ignoring.Add("toward");
            ignoring.Add("towards");
            ignoring.Add("under");
            ignoring.Add("unless");
            ignoring.Add("until");
            ignoring.Add("up");
            ignoring.Add("upon");
            ignoring.Add("us");
            ignoring.Add("used");
            ignoring.Add("very");
            ignoring.Add("via");
            ignoring.Add("was");
            ignoring.Add("we");
            ignoring.Add("well");
            ignoring.Add("were");
            ignoring.Add("what");
            ignoring.Add("whatever");
            ignoring.Add("when");
            ignoring.Add("whence");
            ignoring.Add("whenever");
            ignoring.Add("where");
            ignoring.Add("whereafter");
            ignoring.Add("whereas");
            ignoring.Add("whereby");
            ignoring.Add("wherein");
            ignoring.Add("whereupon");
            ignoring.Add("wherever");
            ignoring.Add("whether");
            ignoring.Add("which");
            ignoring.Add("while");
            ignoring.Add("whither");
            ignoring.Add("who");
            ignoring.Add("whoever");
            ignoring.Add("whole");
            ignoring.Add("whom");
            ignoring.Add("whose");
            ignoring.Add("why");
            ignoring.Add("will");
            ignoring.Add("with");
            ignoring.Add("within");
            ignoring.Add("without");
            ignoring.Add("would");
            ignoring.Add("yes");
            ignoring.Add("yet");
            ignoring.Add("hey");
            ignoring.Add("you");
            ignoring.Add("your");
            ignoring.Add("yours");
            ignoring.Add("yourself");
            ignoring.Add("yourselves");
            ignoring.Add("is");
            ignoring.Add("about");
            ignoring.Add("accounts");
            ignoring.Add("hard");
            ignoring.Add("best");
            ignoring.Add("using");
            ignoring.Add("long");
            ignoring.Add("passphrase");
            ignoring.Add("length");
            ignoring.Add("symbols");
            ignoring.Add("stands");
            ignoring.Add("computers");
            ignoring.Add("website");
            ignoring.Add("steal");
            ignoring.Add("someone");
            ignoring.Add("streaming");
            ignoring.Add("sharing");
            ignoring.Add("information");
            ignoring.Add("offical");
            ignoring.Add("malicious");
            ignoring.Add("habits");
            ignoring.Add("tools");
            ignoring.Add("digital");
            ignoring.Add("internet");
            ignoring.Add("spreading");
            ignoring.Add("Togther");
            ignoring.Add("designed");
            ignoring.Add("authorised");
            ignoring.Add("professionals");
            ignoring.Add("claiming");
            ignoring.Add("scramble");
            ignoring.Add("ready");
            ignoring.Add("the");

        }//end of method 

        //create a method to store the list of answers
        public void answers(ArrayList add_answers  )
        {//start of list method

            add_answers.Add("greeting i'm doing well, thanks for asking! how are you doing today ?");
            add_answers.Add("greeting i'm great today, thanks for asking! how can i help you today ?");
            add_answers.Add("greeting doing good! hope you are also doing well today ?");


            add_answers.Add("My purpose is to educate safe online and guide your cyber questions.");
            add_answers.Add("You can ask me anything related to cyber such as what is cybersecurity, phishing, safe browsing, firewall, password safety, cloud security, the big three domain and VPN.");
            add_answers.Add("My purpose is to help you understand  monitoring networks, systems, and endpoints for suspicious behavior.");


            add_answers.Add("cybersecurity is the practice of protecting systems, networks, programs, devices, and data from digital attacks.");
            add_answers.Add("Think of it as the digital equivalent of home security. You wouldn't leave your front door wide open, your valuables on the porch, and a key under the mat. In the digital world, cybersecurity is the combination of locks, alarms, and security guards that keep hackers out of your personal and professional life.");
            add_answers.Add("cybersecurity protects critical infrastructure—like power grids, hospitals, and military systems—from foreign adversaries or terrorist groups..");


            add_answers.Add("phishing is a type of cyberattack where scammers pretend to be someone you trust—like a bank, a popular streaming service, or even a co-worker—to trick you into sharing sensitive information.");
            add_answers.Add("They usually send emails, text messages, or direct messages that look official and often create a sense of urgency, claiming there is a problem with your account or a prize waiting for you.");
            add_answers.Add("If you click on a malicious link or open an attachment, you might accidentally download harmful software or be led to a fake website designed to steal your passwords, credit card numbers, or personal identity details. The best way to stay safe is to avoid clicking on suspicious links and to always double-check the sender's actual email address before responding.");

            add_answers.Add("safe browsing refers to the habits and tools you use to protect yourself from digital threats while navigating the internet.");
            add_answers.Add(" It involves using secure, updated web browsers that can automatically detect and block dangerous websites known for spreading malware or hosting phishing scams.");
            add_answers.Add("You can practice safe browsing by looking for the padlock icon in the address bar, which indicates an encrypted connection, and by being cautious of \"too good to be true\" offers or pop-up windows. By staying on reputable sites and avoiding suspicious downloads, you create a digital shield that keeps your personal data and your devices safe from hackers.");

            add_answers.Add("At its simplest, a firewall is the first line of defense in network security. It acts as a barrier or a \"digital security guard\" between a trusted internal network (like your home Wi-Fi or a company’s internal network) and an untrusted external network (like the internet).");
            add_answers.Add("Packet Filtering Firewalls (The Traditional Type)\r\nThis is the oldest and most basic type. It inspects packets individually at a surface level, looking only at the source IP address, destination IP address, and port number..");
            add_answers.Add("Stateful Inspection Firewalls\r\nA major step up from packet filtering. These firewalls keep track of the state of active connections. If you initiate a request to a website, the firewall remembers that connection and automatically allows the return traffic from that specific website because it knows you asked for it.");


            add_answers.Add("password safety is about making your accounts hard for hackers to enter. The best way to do this is by using a long passphrase (like a short sentence) instead of a simple word, because length is harder for computers to guess. For instance, a password must be 8-16 characters long. Use symbols like hastag, @, $, etc..");
            add_answers.Add("You should also use a different password for every website so that if one site is hacked, your other accounts stay safe. To keep track of them all, you can use a password manager tool..");
            add_answers.Add("Always turn on Two-Factor Authentication (2FA); this sends a code to your phone as a second lock, ensuring that even if someone steals your password, they still can't get into your account..");


            add_answers.Add("cloud security is the set of technologies and rules designed to protect data, applications, and infrastructure that are stored online rather than on your physical computer. Think of it like a high-tech digital warehouse where a service provider manages the building's security, but you are responsible for locking the door to your specific storage unit.");
            add_answers.Add("It involves using strong encryption to scramble your files so hackers can't read them, setting up multi-factor authentication to verify who is logging in, and constantly monitoring for any unusual activity. Because the \"cloud\" is actually a network of remote servers, cloud security ensures that even if you access your files from different devices or locations, your information remains private and shielded from cyber threats.");
            add_answers.Add("cloud security is essential for protecting sensitive information and maintaining privacy.");


            add_answers.Add("the big three domain in cybersecurity refers to the CIA Triad, which stands for Confidentiality, Integrity, and Availability. Confidentiality is about keeping secrets; it ensures that only authorised people can see sensitive data, much like a locked envelope. Integrity focuses on consistency and trust, making sure that information hasn't been tampered with or changed by unauthorized users during storage or transmission. Finally, Availability ensures that systems and data are ready to use whenever they are needed, meaning websites and apps don't crash when you need them most. Together, these three domains form the foundational \"rulebook\" that security professionals use to build a safe digital environment.");
            add_answers.Add("Together, these three domains form the foundational \"rulebook\" that security professionals use to build a safe digital environment.");

            add_answers.Add("In cybersecurity, a VPN (Virtual Private Network) is a tool designed to establish a secure, encrypted connection over a less secure network, such as the public internet.");
            add_answers.Add("vpn it encrypts your internet traffic for safety.");
            add_answers.Add("Encryption: The VPN software on your device scrambles your data before it even leaves your computer or phone.");


            //sentiment detection
            add_answers.Add("frustrated i understand you're frustrated. let's work through the issue step by step.");
            add_answers.Add("frustrated it's okay to feel frustrated when things aren't working. i'm here to help.");
            add_answers.Add("frustrated take a breath, we'll fix this together.");


            add_answers.Add("confused that's okay, confusion is normal. i'll explain it clearly for you.");
            add_answers.Add("confused let me break it down step by step so it makes sense.");
            add_answers.Add("confused no worries, i'll help you understand it better.");


            add_answers.Add("worried it's okay to feel worried. i'm here to help you stay safe online.");
            add_answers.Add("worried don't panic, most cybersecurity issues can be fixed quickly.");
            add_answers.Add("worried i understand your concern. let's make sure your information is safe.");


            add_answers.Add("happy that's great to hear! i'm glad things are going well.");
            add_answers.Add("happy awesome! positivity is always good.");
            add_answers.Add("happy i'm happy for you! let me know if you need anything.");


            add_answers.Add("sad i'm sorry you're feeling this way. i'm here for you.");
            add_answers.Add("sad that sounds tough, take things one step at a time.");
            add_answers.Add("sad i hope things improve soon. you can talk to me anytime.");


            add_answers.Add("angry i understand you're angry. let's try solve the issue together.");
            add_answers.Add("angry it's okay to feel angry, but i'll help you fix the problem.");
            add_answers.Add("angry take your time, i'm here to help you sort it out.");
   

        }//end of list method

    } //end of class

} //end of namespace