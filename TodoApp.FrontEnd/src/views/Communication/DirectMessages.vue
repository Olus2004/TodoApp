<template>
  <AdminLayout>
    <PageBreadcrumb title="Direct Messages" />

    <div class="grid grid-cols-1 gap-6 lg:grid-cols-3">
      <!-- Conversations List -->
      <div class="lg:col-span-1">
        <ComponentCard title="Cuộc trò chuyện">
          <div class="mb-3">
            <input
              v-model="searchConversation"
              type="text"
              placeholder="Tìm kiếm..."
              class="h-9 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 placeholder:text-gray-400 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
            />
          </div>

          <div class="space-y-2 max-h-[600px] overflow-y-auto">
            <div
              v-for="conv in filteredConversations"
              :key="conv.userId"
              class="flex cursor-pointer items-center gap-3 rounded-lg border p-3 transition hover:bg-gray-50 dark:border-gray-700 dark:hover:bg-gray-800"
              :class="{ 'border-brand-500 bg-brand-50 dark:bg-brand-900/20': selectedUserId === conv.userId }"
              @click="selectConversation(conv.userId)"
            >
              <div class="flex h-10 w-10 items-center justify-center rounded-full bg-brand-100 text-sm font-medium text-brand-600 dark:bg-brand-900/30 dark:text-brand-300">
                {{ (conv.fullName || conv.userName || 'U').charAt(0).toUpperCase() }}
              </div>
              <div class="flex-1 min-w-0">
                <div class="text-sm font-medium text-gray-900 dark:text-white">
                  {{ conv.fullName || conv.userName || 'Unknown' }}
                </div>
                <div class="truncate text-xs text-gray-500 dark:text-gray-400">
                  {{ conv.lastMessage || 'Chưa có tin nhắn' }}
                </div>
              </div>
              <div v-if="conv.unreadCount > 0" class="flex h-5 w-5 items-center justify-center rounded-full bg-brand-500 text-xs font-medium text-white">
                {{ conv.unreadCount }}
              </div>
            </div>

            <div v-if="conversations.length === 0" class="py-8 text-center text-sm text-gray-500 dark:text-gray-400">
              Chưa có cuộc trò chuyện nào
            </div>
          </div>
        </ComponentCard>
      </div>

      <!-- Messages Area -->
      <div class="lg:col-span-2">
        <ComponentCard v-if="selectedUserId" :title="selectedUserName">
          <div class="flex h-[600px] flex-col">
            <!-- Messages List -->
            <div class="flex-1 space-y-3 overflow-y-auto p-4">
              <div
                v-for="msg in messages"
                :key="msg.messageId"
                class="flex"
                :class="msg.senderId === currentUser?.userId ? 'justify-end' : 'justify-start'"
              >
                <div
                  class="max-w-[70%] rounded-lg px-4 py-2"
                  :class="msg.senderId === currentUser?.userId ? 'bg-brand-500 text-white' : 'bg-gray-100 text-gray-900 dark:bg-gray-800 dark:text-white'"
                >
                  <div class="mb-1 flex items-center gap-2">
                    <span class="text-xs font-medium">
                      {{ msg.senderId === currentUser?.userId ? 'Bạn' : (msg.senderFullName || msg.senderName || 'Unknown') }}
                    </span>
                    <span class="text-xs opacity-70">
                      {{ formatDate(msg.createdAt) }}
                    </span>
                    <span v-if="!msg.isRead && msg.senderId === currentUser?.userId" class="text-xs opacity-70">
                      ✓
                    </span>
                    <span v-if="msg.isRead && msg.senderId === currentUser?.userId" class="text-xs opacity-70">
                      ✓✓
                    </span>
                  </div>
                  <div class="text-sm" v-html="formatMessageContent(msg.content)"></div>
                  <div v-if="msg.taskTitle" class="mt-2 rounded bg-white/20 px-2 py-1 text-xs">
                    📎 Task: {{ msg.taskTitle }}
                  </div>
                </div>
              </div>

              <div v-if="messages.length === 0 && selectedUserId && !isLoadingMessages" class="py-8 text-center text-sm text-gray-500 dark:text-gray-400">
                Chưa có tin nhắn nào. Hãy bắt đầu cuộc trò chuyện!
              </div>
              <div v-if="isLoadingMessages" class="py-8 text-center text-sm text-gray-500 dark:text-gray-400">
                Đang tải tin nhắn...
              </div>
            </div>

            <!-- Message Input -->
            <div class="border-t border-gray-200 p-4 dark:border-gray-700">
              <div class="mb-2 flex gap-2">
                <textarea
                  v-model="newMessage"
                  rows="2"
                  placeholder="Nhập tin nhắn... (dùng @username để mention)"
                  class="flex-1 rounded-lg border border-gray-300 bg-transparent px-3 py-2 text-sm text-gray-800 placeholder:text-gray-400 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                  @keyup.ctrl.enter="sendMessage"
                ></textarea>
                <button
                  type="button"
                  class="rounded-lg bg-brand-500 px-4 py-2 text-sm font-medium text-white hover:bg-brand-600"
                  @click="sendMessage"
                >
                  Gửi
                </button>
              </div>
              <div class="text-xs text-gray-500 dark:text-gray-400">
                Ctrl + Enter để gửi
              </div>
            </div>
          </div>
        </ComponentCard>

        <ComponentCard v-else title="Chọn cuộc trò chuyện">
          <div class="py-12 text-center text-sm text-gray-500 dark:text-gray-400">
            Chọn một cuộc trò chuyện từ danh sách bên trái để bắt đầu
          </div>
        </ComponentCard>
      </div>
    </div>
  </AdminLayout>
</template>

<script setup lang="ts">
import { computed, onMounted, onUnmounted, ref } from 'vue'
import AdminLayout from '@/components/layout/AdminLayout.vue'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import ComponentCard from '@/components/common/ComponentCard.vue'
import { getConversation, sendMessage as sendMessageAPI, markConversationAsRead, type DirectMessage } from '@/services/messageService'
import { getAllUsers, type User } from '@/services/userService'
import { authService } from '@/services/authService'

interface Conversation {
  userId: number
  userName?: string
  fullName?: string
  lastMessage?: string
  lastMessageTime?: string
  unreadCount: number
}

const currentUser = authService.getCurrentUser()
const users = ref<User[]>([])
const conversations = ref<Conversation[]>([])
const messages = ref<DirectMessage[]>([])
const selectedUserId = ref<number | null>(null)
const selectedUserName = ref('')
const newMessage = ref('')
const searchConversation = ref('')
const isLoadingMessages = ref(false)

const filteredConversations = computed(() => {
  const keyword = searchConversation.value.toLowerCase().trim()
  let result = conversations.value
  
  // Sắp xếp theo thời gian tin nhắn mới nhất (mới nhất lên đầu)
  result = [...result].sort((a, b) => {
    // Cuộc trò chuyện có tin nhắn mới nhất lên đầu
    if (a.lastMessageTime && b.lastMessageTime) {
      return new Date(b.lastMessageTime).getTime() - new Date(a.lastMessageTime).getTime()
    }
    // Cuộc trò chuyện có lastMessageTime lên trước
    if (a.lastMessageTime && !b.lastMessageTime) return -1
    if (!a.lastMessageTime && b.lastMessageTime) return 1
    // Cuộc trò chuyện có unreadCount cao hơn lên trước
    if (a.unreadCount !== b.unreadCount) {
      return b.unreadCount - a.unreadCount
    }
    // Sắp xếp theo tên
    return (a.fullName || a.userName || '').localeCompare(b.fullName || b.userName || '')
  })
  
  // Lọc theo từ khóa tìm kiếm
  if (keyword) {
    result = result.filter(conv =>
      (conv.fullName || conv.userName || '').toLowerCase().includes(keyword)
    )
  }
  
  return result
})

const formatDate = (dateStr: string) => {
  if (!dateStr) return ''
  
  // Parse date string - nếu không có timezone indicator, giả định là UTC
  let date: Date
  if (dateStr.endsWith('Z') || dateStr.includes('+') || dateStr.includes('-', 10)) {
    // Có timezone indicator, parse trực tiếp
    date = new Date(dateStr)
  } else {
    // Không có timezone, giả định là UTC và thêm 'Z'
    date = new Date(dateStr.endsWith('Z') ? dateStr : dateStr + 'Z')
  }
  
  // Kiểm tra date hợp lệ
  if (isNaN(date.getTime())) {
    console.warn('Invalid date:', dateStr)
    return dateStr
  }
  
  const now = new Date()
  const diff = now.getTime() - date.getTime()
  const minutes = Math.floor(diff / 60000)
  
  if (minutes < 1) return 'Vừa xong'
  if (minutes < 60) return `${minutes} phút trước`
  if (minutes < 1440) return `${Math.floor(minutes / 60)} giờ trước`
  
  // Hiển thị ngày và giờ theo timezone local
  const today = new Date()
  const isToday = date.toDateString() === today.toDateString()
  const isYesterday = date.toDateString() === new Date(today.getTime() - 86400000).toDateString()
  
  if (isToday) {
    return `Hôm nay ${date.toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit' })}`
  } else if (isYesterday) {
    return `Hôm qua ${date.toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit' })}`
  } else {
    return date.toLocaleDateString('vi-VN', { 
      day: '2-digit', 
      month: '2-digit', 
      year: 'numeric' 
    }) + ' ' + date.toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit' })
  }
}

const formatMessageContent = (content: string) => {
  return content.replace(/@(\w+)/g, '<span class="text-brand-500 font-medium">@$1</span>')
}

const loadConversations = async () => {
  if (!currentUser) return
  try {
    users.value = await getAllUsers()
    
    // Load conversations với tin nhắn mới nhất cho mỗi user
    const conversationPromises = users.value
      .filter(u => u.userId !== currentUser.userId)
      .map(async (user) => {
        try {
          // Lấy tin nhắn mới nhất trong cuộc trò chuyện
          const messages = await getConversation(currentUser.userId, user.userId)
          
          // Tìm tin nhắn mới nhất
          const lastMessage = messages.length > 0 
            ? messages[messages.length - 1] 
            : null
          
          // Đếm số tin nhắn chưa đọc (tin nhắn gửi đến user hiện tại)
          const unreadCount = messages.filter(
            m => !m.isRead && m.receiverId === currentUser.userId
          ).length
          
          return {
            userId: user.userId,
            userName: user.username,
            fullName: user.fullName || user.username,
            lastMessage: lastMessage?.content || '',
            lastMessageTime: lastMessage?.createdAt || undefined,
            unreadCount: unreadCount,
          }
        } catch (error) {
          // Nếu không load được, trả về conversation rỗng
          console.warn(`Error loading conversation with user ${user.userId}:`, error)
          return {
            userId: user.userId,
            userName: user.username,
            fullName: user.fullName || user.username,
            lastMessage: '',
            lastMessageTime: undefined,
            unreadCount: 0,
          }
        }
      })
    
    conversations.value = await Promise.all(conversationPromises)
  } catch (error) {
    console.error('Error loading conversations:', error)
  }
}

const selectConversation = async (userId: number) => {
  if (!currentUser) return
  selectedUserId.value = userId
  const user = users.value.find(u => u.userId === userId)
  selectedUserName.value = user?.fullName || user?.username || 'Unknown'
  
  isLoadingMessages.value = true
  try {
    const loaded = await getConversation(currentUser.userId, userId)
    messages.value = loaded || []
    
    // Demo data - fallback khi API chưa sẵn sàng
    if (messages.value.length === 0) {
      messages.value = [
        {
          messageId: 1,
          senderId: userId,
          senderName: user?.username,
          senderFullName: user?.fullName,
          receiverId: currentUser.userId,
          receiverName: currentUser.username,
          receiverFullName: currentUser.fullName,
          content: 'Chào bạn! Bạn có thể review task #123 giúp tôi không?',
          taskId: 1,
          taskTitle: 'Implement feature X',
          isRead: false,
          createdAt: new Date(Date.now() - 2 * 60 * 60 * 1000).toISOString(),
        },
        {
          messageId: 2,
          senderId: currentUser.userId,
          senderName: currentUser.username,
          senderFullName: currentUser.fullName,
          receiverId: userId,
          receiverName: user?.username,
          receiverFullName: user?.fullName,
          content: 'Được rồi, tôi sẽ review trong vòng 1 giờ nữa nhé!',
          taskId: 1,
          taskTitle: 'Implement feature X',
          isRead: true,
          createdAt: new Date(Date.now() - 1 * 60 * 60 * 1000).toISOString(),
        },
        {
          messageId: 3,
          senderId: userId,
          senderName: user?.username,
          senderFullName: user?.fullName,
          receiverId: currentUser.userId,
          receiverName: currentUser.username,
          receiverFullName: currentUser.fullName,
          content: 'Cảm ơn bạn nhiều! @' + currentUser.username,
          mentions: `[${currentUser.userId}]`,
          isRead: false,
          createdAt: new Date(Date.now() - 30 * 60 * 1000).toISOString(),
        },
      ]
    }
    
    // Mark as read
    try {
      await markConversationAsRead(currentUser.userId, userId)
    } catch (e) {
      console.log('Could not mark as read (demo mode)')
    }
    
    // Cập nhật conversation với tin nhắn mới nhất
    if (messages.value.length > 0) {
      const lastMsg = messages.value[messages.value.length - 1]
      updateConversationAfterMessage(userId, lastMsg.content, lastMsg.createdAt)
    } else {
      await loadConversations()
    }
  } catch (error) {
    console.error('Error loading messages:', error)
    // Only use demo data if no real data was loaded
    if (messages.value.length === 0) {
      messages.value = [
      {
        messageId: 1,
        senderId: userId,
        senderName: user?.username,
        senderFullName: user?.fullName,
        receiverId: currentUser.userId,
        receiverName: currentUser.username,
        receiverFullName: currentUser.fullName,
        content: 'Chào bạn! Bạn có thể review task #123 giúp tôi không?',
        taskId: 1,
        taskTitle: 'Implement feature X',
        isRead: false,
        createdAt: new Date(Date.now() - 2 * 60 * 60 * 1000).toISOString(),
      },
      {
        messageId: 2,
        senderId: currentUser.userId,
        senderName: currentUser.username,
        senderFullName: currentUser.fullName,
        receiverId: userId,
        receiverName: user?.username,
        receiverFullName: user?.fullName,
        content: 'Được rồi, tôi sẽ review trong vòng 1 giờ nữa nhé!',
        taskId: 1,
        taskTitle: 'Implement feature X',
        isRead: true,
        createdAt: new Date(Date.now() - 1 * 60 * 60 * 1000).toISOString(),
      },
    ]
    }
  } finally {
    isLoadingMessages.value = false
  }
}

const sendMessageHandler = async () => {
  if (!newMessage.value.trim() || !selectedUserId.value || !currentUser) return
  
  const messageContent = newMessage.value.trim()
  newMessage.value = '' // Clear input immediately for better UX
  
  try {
    const mentions = extractMentions(messageContent)
    const message = await sendMessageAPI({
      receiverId: selectedUserId.value,
      content: messageContent,
      mentions,
    }, currentUser.userId)
    
    if (message) {
      // Reload conversation to get updated messages
      await selectConversation(selectedUserId.value)
      // Update conversation list to move this conversation to top
      await updateConversationAfterMessage(selectedUserId.value, messageContent, message.createdAt)
    } else {
      // Demo mode - add message locally
      const newMsg: DirectMessage = {
        messageId: Date.now(),
        senderId: currentUser.userId,
        senderName: currentUser.username,
        senderFullName: currentUser.fullName,
        receiverId: selectedUserId.value,
        receiverName: users.value.find(u => u.userId === selectedUserId.value)?.username,
        receiverFullName: users.value.find(u => u.userId === selectedUserId.value)?.fullName,
        content: messageContent,
        mentions: mentions.length > 0 ? JSON.stringify(mentions) : undefined,
        isRead: false,
        createdAt: new Date().toISOString(),
      }
      messages.value.push(newMsg)
      await updateConversationAfterMessage(selectedUserId.value, messageContent, newMsg.createdAt)
    }
  } catch (error) {
    console.error('Error sending message:', error)
    // Demo mode - add message locally even if API fails
    const newMsg: DirectMessage = {
      messageId: Date.now(),
      senderId: currentUser.userId,
      senderName: currentUser.username,
      senderFullName: currentUser.fullName,
      receiverId: selectedUserId.value,
      receiverName: users.value.find(u => u.userId === selectedUserId.value)?.username,
      receiverFullName: users.value.find(u => u.userId === selectedUserId.value)?.fullName,
      content: messageContent,
      mentions: extractMentions(messageContent).length > 0 ? JSON.stringify(extractMentions(messageContent)) : undefined,
      isRead: false,
      createdAt: new Date().toISOString(),
    }
    messages.value.push(newMsg)
    await updateConversationAfterMessage(selectedUserId.value, messageContent, newMsg.createdAt)
  }
}

// Cập nhật conversation sau khi gửi/nhận tin nhắn
const updateConversationAfterMessage = async (userId: number, messageContent: string, messageTime: string) => {
  const conversation = conversations.value.find(c => c.userId === userId)
  if (conversation) {
    conversation.lastMessage = messageContent
    conversation.lastMessageTime = messageTime
    // Conversation sẽ tự động sắp xếp lại nhờ computed filteredConversations
  } else {
    // Nếu chưa có conversation, thêm mới
    const user = users.value.find(u => u.userId === userId)
    if (user) {
      // Load unreadCount cho conversation mới
      try {
        const messages = await getConversation(currentUser!.userId, userId)
        const unreadCount = messages.filter(
          m => !m.isRead && m.receiverId === currentUser!.userId
        ).length
        conversations.value.push({
          userId: user.userId,
          userName: user.username,
          fullName: user.fullName || user.username,
          lastMessage: messageContent,
          lastMessageTime: messageTime,
          unreadCount: unreadCount,
        })
      } catch (error) {
        conversations.value.push({
          userId: user.userId,
          userName: user.username,
          fullName: user.fullName || user.username,
          lastMessage: messageContent,
          lastMessageTime: messageTime,
          unreadCount: 0,
        })
      }
    }
  }
  // Chỉ reload unreadCount cho conversation này, không reload toàn bộ
  if (conversation && currentUser) {
    try {
      const messages = await getConversation(currentUser.userId, userId)
      const unreadCount = messages.filter(
        m => !m.isRead && m.receiverId === currentUser.userId
      ).length
      conversation.unreadCount = unreadCount
    } catch (error) {
      console.warn('Error updating unread count:', error)
    }
  }
}

const sendMessage = sendMessageHandler

const extractMentions = (text: string): number[] => {
  const mentions: number[] = []
  const mentionRegex = /@(\w+)/g
  let match
  while ((match = mentionRegex.exec(text)) !== null) {
    const user = users.value.find(u => (u.username || '').toLowerCase() === match[1].toLowerCase())
    if (user) {
      mentions.push(user.userId)
    }
  }
  return mentions
}

// Auto-refresh conversations periodically to catch new messages
let conversationRefreshInterval: number | null = null

onMounted(async () => {
  await loadConversations()
  // Refresh conversations every 10 seconds to catch new messages
  conversationRefreshInterval = window.setInterval(async () => {
    await loadConversations()
  }, 10000)
})

onUnmounted(() => {
  if (conversationRefreshInterval) {
    clearInterval(conversationRefreshInterval)
  }
})
</script>
