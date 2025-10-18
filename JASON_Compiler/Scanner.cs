using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

public enum Token_Class
{
    Int, Float, String, Read, Write, Repeat, Until, If, ElseIf, Else, Then, Return, Endl,
    PlusOp, MinusOp, MultiplyOp, DivideOp, LessThanOp, GreaterThanOp, EqualOp, NotEqualOp, AndOp, OrOp,
    AssignmentOp, LParanthesis, RParanthesis, LCurly, RCurly, Semicolon, Comma, Identifier, Number, StringLiteral,Comment
}
namespace TINY_Compiler
{
    

    public class Token
    {
       public string lex;
       public Token_Class token_type;
    }

    public class Scanner
    {
        public List<Token> Tokens = new List<Token>();
        Dictionary<string, Token_Class> ReservedWords = new Dictionary<string, Token_Class>();
        Dictionary<string, Token_Class> Operators = new Dictionary<string, Token_Class>();

        public Scanner()
        {
            ReservedWords.Add("int", Token_Class.Int);
            ReservedWords.Add("float", Token_Class.Float);
            ReservedWords.Add("string", Token_Class.String);
            ReservedWords.Add("read", Token_Class.Read);
            ReservedWords.Add("write", Token_Class.Write);
            ReservedWords.Add("repeat", Token_Class.Repeat);
            ReservedWords.Add("until", Token_Class.Until);
            ReservedWords.Add("if", Token_Class.If);
            ReservedWords.Add("elseif", Token_Class.ElseIf);
            ReservedWords.Add("else", Token_Class.Else);
            ReservedWords.Add("then", Token_Class.Then);
            ReservedWords.Add("return", Token_Class.Return);
            ReservedWords.Add("endl", Token_Class.Endl);

            Operators.Add("+", Token_Class.PlusOp);
            Operators.Add("-", Token_Class.MinusOp);
            Operators.Add("*", Token_Class.MultiplyOp);
            Operators.Add("/", Token_Class.DivideOp);

            // Condition Operators
            Operators.Add("<", Token_Class.LessThanOp);
            Operators.Add(">", Token_Class.GreaterThanOp);
            Operators.Add("=", Token_Class.EqualOp);
            Operators.Add("<>", Token_Class.NotEqualOp);

            // Boolean Operators
            Operators.Add("&&", Token_Class.AndOp);
            Operators.Add("||", Token_Class.OrOp);

            // Don't forget the assignment operator from your spec!
            Operators.Add(":=", Token_Class.AssignmentOp);
            // Punctuation and Delimiters
            Operators.Add("(", Token_Class.LParanthesis);
            Operators.Add(")", Token_Class.RParanthesis);
            Operators.Add("{", Token_Class.LCurly);
            Operators.Add("}", Token_Class.RCurly);
            Operators.Add(";", Token_Class.Semicolon);
            Operators.Add(",", Token_Class.Comma);

        }

        public void StartScanning(string SourceCode)
        {
            for (int i = 0; i < SourceCode.Length; i++)
            {
                int j = i;
                char CurrentChar = SourceCode[i];
                string CurrentLexeme = CurrentChar.ToString();

                if (CurrentChar == ' ' || CurrentChar == '\r' || CurrentChar == '\n')
                    continue;
                if (char.IsLetter(CurrentChar)) //if you read a character
                {
                    j++;
                    if (j < SourceCode.Length)
                        CurrentChar = SourceCode[j];


                    while (j < SourceCode.Length && char.IsLetterOrDigit(CurrentChar))
                    {

                        CurrentLexeme += CurrentChar;

                        j++;

                        if (j < SourceCode.Length)
                            CurrentChar = SourceCode[j];


                    }

                    i = j - 1;
                    // Now we have the full lexeme
                    FindTokenClass(CurrentLexeme);
                }
                else if (char.IsDigit(CurrentChar))
                {
                    j++;
                    if (j < SourceCode.Length)
                        CurrentChar = SourceCode[j];

                    while (j < SourceCode.Length && char.IsDigit(CurrentChar))
                    {

                        CurrentLexeme += CurrentChar;

                        j++;

                        if (j < SourceCode.Length)
                            CurrentChar = SourceCode[j];



                    }
                    if (CurrentChar == '.')
                    {
                        CurrentLexeme += CurrentChar;
                        j++;
                        if (j < SourceCode.Length)
                            CurrentChar = SourceCode[j];
                        while (j < SourceCode.Length && char.IsDigit(CurrentChar))
                        {
                            CurrentLexeme += CurrentChar;
                            j++;
                            if (j < SourceCode.Length)
                                CurrentChar = SourceCode[j];


                        }
                    }
                    i = j - 1;
                    FindTokenClass(CurrentLexeme);

                }
                else if (CurrentChar == '"')
                {
                    j++;
                    if (j < SourceCode.Length)
                        CurrentChar = SourceCode[j];
                    while (j < SourceCode.Length && (CurrentChar != '"'))
                    {
                        CurrentLexeme += CurrentChar;
                        j++;
                        if (j < SourceCode.Length)
                            CurrentChar = SourceCode[j];
                    }
                    if (CurrentChar == '"')
                    {
                        CurrentLexeme += CurrentChar;
                        j++;
                    }

                    i = j - 1;

                    FindTokenClass(CurrentLexeme);




                }
                else if (CurrentChar == '/')
                {
                    j++;
                    if (j < SourceCode.Length)
                        CurrentChar = SourceCode[j];
                    if (CurrentChar == '*')
                    {
                        while (j < SourceCode.Length)
                        {

                            CurrentLexeme += CurrentChar;


                            j++;
                            if (j < SourceCode.Length)
                                CurrentChar = SourceCode[j];

                            if (CurrentChar == '*')
                            {
                                CurrentLexeme += CurrentChar;
                                j++;
                                if (j < SourceCode.Length)
                                    CurrentChar = SourceCode[j];
                                if (CurrentChar == '/')
                                {
                                    CurrentLexeme += CurrentChar;
                                    j++;
                                    break;
                                }
                            }

                        }

                    }

                    i = j - 1;
                    FindTokenClass(CurrentLexeme);



                }
                else if ((CurrentChar == '+' || CurrentChar == '-' || CurrentChar == '*'))
                {
                    FindTokenClass(CurrentLexeme);
                }
                else if (CurrentChar == '<' || CurrentChar == '>' || CurrentChar == '=')
                {
                    if (CurrentChar == '<')
                    {
                        j++;
                        if (j < SourceCode.Length)
                            CurrentChar = SourceCode[j];
                        if (CurrentChar == '>')
                        {
                            CurrentLexeme += CurrentChar;
                            j++;
                        }
                        i = j - 1;
                    }
                    FindTokenClass(CurrentLexeme);


                }
                else if (CurrentChar == '&')
                {
                    j++;
                    if (j < SourceCode.Length)
                        CurrentChar = SourceCode[j];
                    if (CurrentChar == '&')
                    {
                        CurrentLexeme += CurrentChar;
                        j++;
                    }
                    i = j - 1;
                    FindTokenClass(CurrentLexeme);


                }
                else if (CurrentChar == '|')
                {
                    j++;
                    if (j < SourceCode.Length)
                        CurrentChar = SourceCode[j];
                    if (CurrentChar == '|')
                    {
                        CurrentLexeme += CurrentChar;
                        j++;
                    }
                    i = j - 1;
                    FindTokenClass(CurrentLexeme);
                }
                else if (CurrentChar == '(' || CurrentChar ==')' || CurrentChar == '{' || CurrentChar == '}' || CurrentChar == ';' || CurrentChar == ',')
                {
                    FindTokenClass(CurrentLexeme);
                }
                else if (CurrentChar == ':')
                {
                    j++;
                    if (j < SourceCode.Length)
                        CurrentChar = SourceCode[j];
                    if (CurrentChar == '=')
                    {
                        CurrentLexeme += CurrentChar;
                        j++;
                    }
                    i = j - 1;
                    FindTokenClass(CurrentLexeme);
                }
          

                TINY_Compiler.TokenStream = Tokens;
            }
        }
        void FindTokenClass(string Lex)
        {
            Token_Class TC;
            Token Tok = new Token();
            Tok.lex = Lex;
            //Is it a reserved word?
            if (ReservedWords.TryGetValue(Lex, out TC))
            {
                Tok.token_type = TC;
                Tokens.Add(Tok);
                return;
            }
            //Is it an operator?
            if (Operators.TryGetValue(Lex, out TC))
            {
                Tok.token_type = TC;
                Tokens.Add(Tok);
                return;
            }


            //Is it an identifier?
            if (isIdentifier(Lex))
            {
                Tok.token_type = Token_Class.Identifier;
                Tokens.Add(Tok);
                return;
            }


            //Is it a Constant?
            if (isConstant(Lex))
            {
                Tok.token_type = Token_Class.Number;
                Tokens.Add(Tok);
                return;
            }
            //Is it a String Literal?
            if (isStringLiteral(Lex))
            {
                Tok.token_type = Token_Class.StringLiteral;
                Tokens.Add(Tok);
                return;
            }
            //Is it a Comment?
            if (isComment(Lex))
            {
                // Do nothing for comments
             
                Tok.token_type = Token_Class.Comment;
                Tokens.Add(Tok);


                return;
            }

            //Is it an operator?

            //Is it an undefined?
        }



        bool isIdentifier(string lex)
        {
            bool isValid = true;

            // Check if the lex is an identifier or not.

            Regex regex = new Regex(@"^[A-Za-z][A-Za-z0-9]*$");
            if (!regex.IsMatch(lex))
            {
                isValid = false;
            }

            return isValid;
        }
        bool isConstant(string lex)
        {
            bool isValid = true;
            // Check if the lex is a constant (Number) or not.
            Regex regex = new Regex(@"^[0-9]+(\.[0-9]+)?$");
            if (!regex.IsMatch(lex))
            {
                isValid = false;
            }


            return isValid;
        }

        bool isStringLiteral(string lex)
        {
            bool isValid = true;
            // Check if the lex is a string literal or not.
            Regex regex = new Regex("^\".*\"$");
            if (!regex.IsMatch(lex))
            {
                isValid = false;
            }
            return isValid;
        }/**//**/

        bool isComment(string lex)
        {
            bool isValid = true;
            // Check if the lex is a comment or not.
            Regex regex = new Regex(@"^/\*.*\*/$");
            if (!regex.IsMatch(lex))
            {
                isValid = false;
            }
            return isValid;
        }
    }
}
