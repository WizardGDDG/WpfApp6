using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace RussianLanguageTextbook
{
    public partial class MainWindow : Window
    {
        private int currentQuestionIndex = 0;
        private int score = 0;
        private List<TestQuestion> currentTest;

        public MainWindow()
        {
            InitializeComponent();
            ShowWelcomeScreen();
        }

        private void ShowWelcomeScreen()
        {
            contentTitle.Text = "Добро пожаловать!";
            contentText.Text = "Выберите раздел в меню слева для изучения материала по русскому языку.";
            startTestButton.Visibility = Visibility.Visible;
        }

        private void BtnGrammar_Click(object sender, RoutedEventArgs e)
        {
            contentTitle.Text = "Грамматика";
            contentText.Text = "Грамматика - это раздел лингвистики, который изучает грамматический строй языка.\n\n" +
            "Грамматика включает в себя:\n\n" +
            "• Морфологию - учение о частях речи и их формах\n" +
            "• Синтаксис - учение о предложении и словосочетании\n\n" +
            "Основные единицы грамматики:\n" +
            "• Слово\n" +
            "• Словосочетание\n" +
            "• Предложение\n" +
            "• Текст";
            startTestButton.Visibility = Visibility.Visible;
        }

        private void BtnOrthography_Click(object sender, RoutedEventArgs e)
        {
            contentTitle.Text = "Орфография";
            contentText.Text = "Орфография - это система правил написания слов и их форм.\n\n" +
            "Основные правила орфографии:\n\n" +
            "1. Правописание гласных:\n" +
            " • Безударные гласные в корне\n" +
            " • Чередующиеся гласные\n\n" +
            "2. Правописание согласных:\n" +
            " • Звонкие и глухие согласные\n" +
            " • Непроизносимые согласные\n\n" +
            "3. Правописание приставок:\n" +
            " • Приставки на -з/-с\n" +
            " • Приставки пре-/при-";
            startTestButton.Visibility = Visibility.Visible;
        }

        private void BtnPunctuation_Click(object sender, RoutedEventArgs e)
        {
            contentTitle.Text = "Пунктуация";
            contentText.Text = "Пунктуация - это система знаков препинания и правил их употребления.\n\n" +
            "Основные знаки препинания:\n\n" +
            "• Запятая - разделяет однородные члены, части сложного предложения\n" +
            "• Точка - завершает повествовательное предложение\n" +
            "• Восклицательный знак - завершает восклицательное предложение\n" +
            "• Вопросительный знак - завершает вопросительное предложение\n" +
            "• Тире - ставится между подлежащим и сказуемым, в неполных предложениях\n" +
            "• Двоеточие - вводит объяснение, перечисление, цитату\n" +
            "• Многоточие - обозначает незаконченность высказывания";
            startTestButton.Visibility = Visibility.Visible;
        }

        private void BtnVocabulary_Click(object sender, RoutedEventArgs e)
        {
            contentTitle.Text = "Лексика";
            contentText.Text = "Лексика - это словарный состав языка.\n\n" +
            "Основные понятия лексики:\n\n" +
            "Синонимы - слова, близкие по значению:\n" +
            "• Быстро - стремительно\n" +
            "• Красивый - прекрасный\n\n" +
            "Антонимы - слова, противоположные по значению:\n" +
            "• День - ночь\n" +
            "• Большой - маленький\n\n" +
            "Омонимы - слова, одинаковые по звучанию, но разные по значению:\n" +
            "• Ключ (от замка) - ключ (родник)\n" +
            "• Лук (растение) - лук (оружие)";
            startTestButton.Visibility = Visibility.Visible;
        }

        private void BtnPhonetics_Click(object sender, RoutedEventArgs e)
        {
            contentTitle.Text = "Фонетика";
            contentText.Text = "Фонетика - это раздел языкознания, изучающий звуки речи.\n\n" +
            "Основные понятия фонетики:\n\n" +
            "Звуки речи делятся на:\n" +
            "• Гласные (а, о, у, э, ы, и)\n" +
            "• Согласные (б, в, г, д, ж, з и др.)\n\n" +
            "Согласные бывают:\n" +
            "• Звонкие и глухие\n" +
            "• Твердые и мягкие\n" +
            "• Парные и непарные\n\n" +
            "Фонетическая транскрипция - специальная запись, передающая звучание слова.";
            startTestButton.Visibility = Visibility.Visible;
        }

        private void BtnMorphology_Click(object sender, RoutedEventArgs e)
        {
            contentTitle.Text = "Морфология";
            contentText.Text = "Морфология - это раздел грамматики, изучающий части речи и их формы.\n\n" +
            "Самостоятельные части речи:\n" +
            "1. Имя существительное\n" +
            "2. Имя прилагательное\n" +
            "3. Имя числительное\n" +
            "4. Местоимение\n" +
            "5. Глагол\n" +
            "6. Наречие\n\n" +
            "Служебные части речи:\n" +
            "1. Предлог\n" +
            "2. Союз\n" +
            "3. Частица\n\n" +
            "Особую группу составляют междометия.";
            startTestButton.Visibility = Visibility.Visible;
        }

        // Класс для вопросов теста
        public class TestQuestion
        {
            public string Question { get; set; }
            public List<string> Options { get; set; }
            public int CorrectAnswerIndex { get; set; }
        }

        // Создаем тест по грамматике
        private List<TestQuestion> CreateGrammarTest()
        {
            return new List<TestQuestion>
            {
                new TestQuestion
                {
                    Question = "Что изучает морфология?",
                    Options = new List<string>
                    {
                        "Звуки речи",
                        "Части речи и их формы",
                        "Знаки препинания",
                        "Правила написания слов"
                    },
                    CorrectAnswerIndex = 1
                },
                new TestQuestion
                {
                    Question = "Что такое синтаксис?",
                    Options = new List<string>
                    {
                        "Учение о звуках",
                        "Учение о предложении и словосочетании",
                        "Учение о словарном составе",
                        "Учение о частях речи"
                    },
                    CorrectAnswerIndex = 1
                },
                new TestQuestion
                {
                    Question = "Какая из этих единиц НЕ относится к грамматике?",
                    Options = new List<string>
                    {
                        "Слово",
                        "Предложение",
                        "Звук",
                        "Текст"
                    },
                    CorrectAnswerIndex = 2
                }
            };
        }

        // Начать тест
        private void StartTestButton_Click(object sender, RoutedEventArgs e)
        {
            currentTest = CreateGrammarTest();
            currentQuestionIndex = 0;
            score = 0;
            ShowQuestion(currentQuestionIndex);
            startTestButton.Visibility = Visibility.Collapsed;
            testPanel.Visibility = Visibility.Visible;
        }

        // Показать вопрос
        private void ShowQuestion(int index)
        {
            if (index < currentTest.Count)
            {
                var question = currentTest[index];
                contentTitle.Text = $"Вопрос {index + 1} из {currentTest.Count}";
                contentText.Text = question.Question;

                // Очищаем старые варианты ответов
                optionsStackPanel.Children.Clear();

                // Добавляем радиокнопки с вариантами ответов
                for (int i = 0; i < question.Options.Count; i++)
                {
                    var radioButton = new RadioButton
                    {
                        Content = question.Options[i],
                        Tag = i,
                        Margin = new Thickness(0, 5, 0, 0)
                    };
                    optionsStackPanel.Children.Add(radioButton);
                }
            }
        }

        // Проверить ответ
        private void CheckAnswerButton_Click(object sender, RoutedEventArgs e)
        {
            // Ищем выбранный ответ
            int selectedAnswer = -1;
            foreach (RadioButton rb in optionsStackPanel.Children)
            {
                if (rb.IsChecked == true)
                {
                    selectedAnswer = (int)rb.Tag;
                    break;
                }
            }

            if (selectedAnswer == -1)
            {
                MessageBox.Show("Выберите вариант ответа!");
                return;
            }

            // Проверяем правильность
            var currentQuestion = currentTest[currentQuestionIndex];
            if (selectedAnswer == currentQuestion.CorrectAnswerIndex)
            {
                score++;
                MessageBox.Show("Правильно! ✅");
            }
            else
            {
                MessageBox.Show($"Неправильно. Правильный ответ: {currentQuestion.Options[currentQuestion.CorrectAnswerIndex]}");
            }

            // Переход к следующему вопросу
            currentQuestionIndex++;

            if (currentQuestionIndex < currentTest.Count)
            {
                ShowQuestion(currentQuestionIndex);
            }
            else
            {
                ShowTestResults();
            }
        }

        // Показать результаты
        private void ShowTestResults()
        {
            contentTitle.Text = "Результаты теста";
            contentText.Text = $"Вы ответили правильно на {score} из {currentTest.Count} вопросов.\n\n";

            if (score == currentTest.Count)
                contentText.Text += "Отлично! Вы отлично знаете материал! 🎉";
            else if (score >= currentTest.Count / 2)
                contentText.Text += "Хорошо! Есть что повторить. 👍";
            else
                contentText.Text += "Нужно повторить материал. 📚";

            testPanel.Visibility = Visibility.Collapsed;
            startTestButton.Visibility = Visibility.Visible;
        }
    }
}