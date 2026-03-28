import telebot
from telebot import types 
import random

TOKEN = '8024830446:AAH1OLJZ7nAtAGkjYlP2X-dCUTuG2QNJ5GM'
bot = telebot.TeleBot(TOKEN)

DB_FILE = "stats.txt"

def update_stats(user_id):
    users = set()
    try:
        with open(DB_FILE, "r") as f:
            users = set(f.read().splitlines())
    except FileNotFoundError:
        pass
    if str(user_id) not in users:
        with open(DB_FILE, "a") as f:
            f.write(f"{user_id}\n")

@bot.message_handler(commands=['start'])
def start(message):
    update_stats(message.from_user.id)
    
    markup = types.ReplyKeyboardMarkup(resize_keyboard=True, row_width=2)
    btn1 = types.KeyboardButton("⚽ Футбол")
    btn2 = types.KeyboardButton("🏀 Баскетбол")
    btn3 = types.KeyboardButton("🏆 Топ подій дня")
    btn4 = types.KeyboardButton("❓ Вікторина")
    btn5 = types.KeyboardButton("📊 Статистика бота")
    markup.add(btn1, btn2, btn3, btn4, btn5)
    
    bot.send_message(message.chat.id, 
                     f"👋 Привіт, {message.from_user.first_name}!\n"
                     "Я твій персональний спортивний інформер 🏅\n"
                     "Обери розділ, який тебе цікавить:", 
                     reply_markup=markup)

@bot.message_handler(content_types=['text'])
def handle_text(message):
    if message.text == "⚽ Футбол":
        markup = types.InlineKeyboardMarkup()
        markup.add(types.InlineKeyboardButton("🇪🇺 Ліга Чемпіонів", callback_data='ucl'))
        markup.add(types.InlineKeyboardButton("🏴󠁧󠁢󠁥󠁮󠁧󠁿 Англійська Прем'єр-ліга", callback_data='epl'))
        markup.add(types.InlineKeyboardButton("🇺🇦 Українська Прем'єр-ліга", callback_data='upl'))
        bot.send_message(message.chat.id, "Обери турнір для перегляду результатів:", reply_markup=markup)

    elif message.text == "🏀 Баскетбол":
        markup = types.InlineKeyboardMarkup()
        markup.add(types.InlineKeyboardButton("🇺🇸 NBA", callback_data='nba'))
        markup.add(types.InlineKeyboardButton("🇪🇺 Євроліга", callback_data='euro'))
        bot.send_message(message.chat.id, "Обери лігу:", reply_markup=markup)

    elif message.text == "🏆 Топ подій дня":
        events = (
            "🔥 **Сьогодні о 22:00:** Ель-Класіко! Реал проти Барселони!\n"
            "🎾 **Теніс:** Початок фіналу Ролан Гаррос через 2 години.\n"
            "🏎 **F1:** Кваліфікація Гран-прі Монако завершена."
        )
        bot.send_message(message.chat.id, events, parse_mode="Markdown")

    elif message.text == "❓ Вікторина":
        questions = [
            ("Хто виграв ЧС-2022 з футболу?", "Аргентина"),
            ("Скільки гравців у баскетбольній команді на майданчику?", "5"),
            ("В якому виді спорту використовують шайбу?", "Хокей")
        ]
        q, a = random.choice(questions)
        bot.send_message(message.chat.id, f"Питання: {q}\n\n(Відповідь з'явиться через 5 секунд...)")
        import time
        time.sleep(5)
        bot.send_message(message.chat.id, f"Правильна відповідь: {a} ✅")

    elif message.text == "📊 Статистика бота":
        try:
            with open(DB_FILE, "r") as f:
                count = len(f.read().splitlines())
            bot.send_message(message.chat.id, f"📈 Кількість фанатів спорту в цьому боті: {count}")
        except FileNotFoundError:
            bot.send_message(message.chat.id, "Статистика поки порожня.")

@bot.callback_query_handler(func=lambda call: True)
def callback_inline(call):
    if call.data == "ucl":
        bot.edit_message_text(chat_id=call.message.chat.id, message_id=call.message.message_id, 
                              text="🇪🇺 **Ліга Чемпіонів:**\nРеал 2:0 Боруссія\nБаварія 2:2 Реал")
    elif call.data == "epl":
        bot.edit_message_text(chat_id=call.message.chat.id, message_id=call.message.message_id, 
                              text="🏴󠁧󠁢󠁥󠁮󠁧󠁿 **АПЛ:**\nМан Сіті 3:1 Вест Гем\nАрсенал 2:1 Евертон")
    elif call.data == "upl":
        bot.edit_message_text(chat_id=call.message.chat.id, message_id=call.message.message_id, 
                              text="🇺🇦 **УПЛ:**\nШахтар 1:0 Динамо\nКривбас 2:0 Полісся")
    
    elif call.data == "nba":
        bot.edit_message_text(chat_id=call.message.chat.id, message_id=call.message.message_id, 
                              text="🇺🇸 **NBA:**\nБостон 120:102 Маямі\nДаллас 115:108 Оклахома")
    elif call.data == "euro":
        bot.edit_message_text(chat_id=call.message.chat.id, message_id=call.message.message_id, 
                              text="🇪🇺 **Євроліга:**\nПанатінаїкос 95:80 Реал Мадрид")
    
    bot.answer_callback_query(callback_query_id=call.id)

print("Бот запущений та готовий до спортивних звершень!")
bot.polling(none_stop=True)


