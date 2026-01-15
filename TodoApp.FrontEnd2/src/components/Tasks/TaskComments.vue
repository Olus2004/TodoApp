<template>
  <div class="space-y-4">
    <div class="flex items-center justify-between">
      <h3 class="text-lg font-semibold text-gray-900 dark:text-white">Bình luận</h3>
      <button
        @click="showCommentForm = !showCommentForm"
        class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 transition-colors"
      >
        <svg class="w-5 h-5 inline mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
        </svg>
        Thêm bình luận
      </button>
    </div>

    <!-- Comment Form -->
    <div v-if="showCommentForm" class="bg-white dark:bg-gray-800 rounded-lg p-4 border border-gray-200 dark:border-gray-700">
      <form @submit.prevent="handleSubmitComment" class="space-y-4">
        <div>
          <textarea
            v-model="newComment.content"
            rows="4"
            placeholder="Viết bình luận của bạn..."
            required
            class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
          ></textarea>
        </div>
        <div class="flex items-center justify-between">
          <div class="flex items-center space-x-2">
            <label class="text-sm text-gray-600 dark:text-gray-400">
              <input
                v-model="newComment.isPrivate"
                type="checkbox"
                class="rounded border-gray-300 text-blue-600 focus:ring-blue-500"
              />
              <span class="ml-2">Bình luận riêng tư</span>
            </label>
          </div>
          <div class="flex items-center space-x-2">
            <button
              type="button"
              @click="showCommentForm = false"
              class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 dark:bg-gray-700 dark:text-gray-300 dark:border-gray-600"
            >
              Hủy
            </button>
            <button
              type="submit"
              :disabled="submitting"
              class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 disabled:opacity-50 transition-colors"
            >
              {{ submitting ? 'Đang đăng...' : 'Đăng bình luận' }}
            </button>
          </div>
        </div>
      </form>
    </div>

    <!-- Comments List -->
    <div v-if="loading" class="flex items-center justify-center py-8">
      <div class="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600"></div>
    </div>

    <div v-else-if="comments.length === 0" class="text-center py-8 text-gray-500 dark:text-gray-400">
      <svg class="mx-auto h-12 w-12 mb-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 12h.01M12 12h.01M16 12h.01M21 12c0 4.418-4.03 8-9 8a9.863 9.863 0 01-4.255-.949L3 20l1.395-3.72C3.512 15.042 3 13.574 3 12c0-4.418 4.03-8 9-8s9 3.582 9 8z" />
      </svg>
      <p>Chưa có bình luận nào. Hãy là người đầu tiên bình luận!</p>
    </div>

    <div v-else class="space-y-4">
      <div
        v-for="comment in comments"
        :key="comment.commentId"
        class="bg-white dark:bg-gray-800 rounded-lg p-4 border border-gray-200 dark:border-gray-700"
      >
        <!-- Main Comment -->
        <div class="flex items-start space-x-3">
          <img
            v-if="comment.authorAvatar"
            :src="comment.authorAvatar"
            :alt="comment.authorName"
            class="w-10 h-10 rounded-full"
          />
          <div
            v-else
            class="w-10 h-10 rounded-full bg-gradient-to-br from-blue-500 to-purple-600 flex items-center justify-center text-white font-bold"
          >
            {{ comment.authorName?.charAt(0)?.toUpperCase() || 'U' }}
          </div>
          <div class="flex-1">
            <div class="flex items-center justify-between mb-2">
              <div>
                <span class="font-semibold text-gray-900 dark:text-white">{{ comment.authorName }}</span>
                <span v-if="comment.isPrivate" class="ml-2 px-2 py-0.5 text-xs bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200 rounded-full">
                  Riêng tư
                </span>
                <span class="ml-2 text-sm text-gray-500 dark:text-gray-400">{{ formatDate(comment.createdAt) }}</span>
              </div>
              <div v-if="comment.canEdit" class="flex items-center space-x-2">
                <button
                  @click="editComment(comment)"
                  class="text-gray-400 hover:text-blue-600 transition-colors"
                >
                  <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
                  </svg>
                </button>
                <button
                  @click="deleteComment(comment.commentId)"
                  class="text-gray-400 hover:text-red-600 transition-colors"
                >
                  <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                  </svg>
                </button>
              </div>
            </div>
            <div v-if="comment.editing" class="mb-2">
              <textarea
                v-model="comment.editContent"
                rows="3"
                class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
              ></textarea>
              <div class="flex items-center space-x-2 mt-2">
                <button
                  @click="saveComment(comment)"
                  class="px-3 py-1 text-sm text-white bg-blue-600 rounded-lg hover:bg-blue-700"
                >
                  Lưu
                </button>
                <button
                  @click="cancelEdit(comment)"
                  class="px-3 py-1 text-sm text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50"
                >
                  Hủy
                </button>
              </div>
            </div>
            <p v-else class="text-gray-700 dark:text-gray-300 whitespace-pre-wrap">{{ comment.content }}</p>
            <div class="mt-2 flex items-center space-x-4">
              <button
                @click="toggleReply(comment)"
                class="text-sm text-blue-600 hover:text-blue-700 dark:text-blue-400 transition-colors"
              >
                {{ comment.showReply ? 'Ẩn trả lời' : 'Trả lời' }}
              </button>
              <button
                @click="toggleLike(comment)"
                class="text-sm flex items-center space-x-1"
                :class="comment.isLiked ? 'text-red-600' : 'text-gray-600 dark:text-gray-400'"
              >
                <svg class="w-4 h-4" fill="currentColor" viewBox="0 0 20 20">
                  <path
                    fill-rule="evenodd"
                    d="M3.172 5.172a4 4 0 015.656 0L10 6.343l1.172-1.171a4 4 0 115.656 5.656L10 17.657l-6.828-6.829a4 4 0 010-5.656z"
                    clip-rule="evenodd"
                  />
                </svg>
                <span>{{ comment.likesCount || 0 }}</span>
              </button>
            </div>
          </div>
        </div>

        <!-- Reply Form -->
        <div v-if="comment.showReply" class="mt-4 ml-13">
          <form @submit.prevent="handleReply(comment)" class="space-y-2">
            <textarea
              v-model="comment.replyContent"
              rows="2"
              placeholder="Viết trả lời..."
              class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
            ></textarea>
            <div class="flex items-center justify-end space-x-2">
              <button
                type="button"
                @click="comment.showReply = false"
                class="px-3 py-1 text-sm text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50"
              >
                Hủy
              </button>
              <button
                type="submit"
                class="px-3 py-1 text-sm text-white bg-blue-600 rounded-lg hover:bg-blue-700"
              >
                Trả lời
              </button>
            </div>
          </form>
        </div>

        <!-- Replies -->
        <div v-if="comment.replies && comment.replies.length > 0" class="mt-4 ml-13 space-y-3 border-l-2 border-gray-200 dark:border-gray-700 pl-4">
          <div
            v-for="reply in comment.replies"
            :key="reply.commentId"
            class="flex items-start space-x-3"
          >
            <img
              v-if="reply.authorAvatar"
              :src="reply.authorAvatar"
              :alt="reply.authorName"
              class="w-8 h-8 rounded-full"
            />
            <div
              v-else
              class="w-8 h-8 rounded-full bg-gradient-to-br from-green-500 to-blue-600 flex items-center justify-center text-white text-xs font-bold"
            >
              {{ reply.authorName?.charAt(0)?.toUpperCase() || 'U' }}
            </div>
            <div class="flex-1">
              <div class="flex items-center justify-between mb-1">
                <div>
                  <span class="text-sm font-semibold text-gray-900 dark:text-white">{{ reply.authorName }}</span>
                  <span class="ml-2 text-xs text-gray-500 dark:text-gray-400">{{ formatDate(reply.createdAt) }}</span>
                </div>
                <button
                  v-if="reply.canEdit"
                  @click="deleteComment(reply.commentId)"
                  class="text-gray-400 hover:text-red-600 transition-colors"
                >
                  <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                  </svg>
                </button>
              </div>
              <p class="text-sm text-gray-700 dark:text-gray-300 whitespace-pre-wrap">{{ reply.content }}</p>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { commentService, type Comment, type CreateCommentRequest } from '@/services/commentService'
import { getCurrentUserId } from '@/utils/auth'

interface Props {
  taskId: number
}

interface ExtendedComment extends Comment {
  showReply?: boolean
  replyContent?: string
  editing?: boolean
  editContent?: string
  authorName?: string
  authorAvatar?: string
  canEdit?: boolean
  isLiked?: boolean
  likesCount?: number
  replies?: ExtendedComment[]
  isPrivate?: boolean
}

const props = defineProps<Props>()

const loading = ref(false)
const submitting = ref(false)
const comments = ref<ExtendedComment[]>([])
const showCommentForm = ref(false)

const newComment = ref({
  content: '',
  isPrivate: false,
})

const formatDate = (dateString: string) => {
  const date = new Date(dateString)
  const now = new Date()
  const diffMs = now.getTime() - date.getTime()
  const diffMins = Math.floor(diffMs / 60000)
  const diffHours = Math.floor(diffMs / 3600000)
  const diffDays = Math.floor(diffMs / 86400000)

  if (diffMins < 1) return 'Vừa xong'
  if (diffMins < 60) return `${diffMins} phút trước`
  if (diffHours < 24) return `${diffHours} giờ trước`
  if (diffDays < 7) return `${diffDays} ngày trước`
  return date.toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' })
}

const loadComments = async () => {
  loading.value = true
  try {
    const response = await commentService.getCommentsByTaskId(props.taskId)
    if (response.data) {
      const allComments = response.data as ExtendedComment[]
      const mainComments = allComments.filter((c) => !c.parentCommentId)
      const replies = allComments.filter((c) => c.parentCommentId)

      comments.value = mainComments.map((c) => {
        const commentReplies = replies.filter((r) => r.parentCommentId === c.commentId)
        return {
          ...c,
          authorName: c.fullName || c.userName || 'Người dùng',
          canEdit: c.userId === getCurrentUserId(),
          isLiked: false,
          likesCount: 0,
          showReply: false,
          replyContent: '',
          editing: false,
          editContent: c.content,
          replies: commentReplies.map((r) => ({
            ...r,
            authorName: r.fullName || r.userName || 'Người dùng',
            canEdit: r.userId === getCurrentUserId(),
          })),
        }
      })
    }
  } catch (error) {
    console.error('Error loading comments:', error)
  } finally {
    loading.value = false
  }
}

const handleSubmitComment = async () => {
  submitting.value = true
  try {
    const userId = getCurrentUserId()
    if (userId) {
      const request: CreateCommentRequest = {
        taskId: props.taskId,
        content: newComment.value.content,
      }
      await commentService.createComment(request, userId)
      newComment.value = { content: '', isPrivate: false }
      showCommentForm.value = false
      await loadComments()
    }
  } catch (error) {
    console.error('Error submitting comment:', error)
    alert('Có lỗi xảy ra khi đăng bình luận')
  } finally {
    submitting.value = false
  }
}

const handleReply = async (comment: ExtendedComment) => {
  if (!comment.replyContent?.trim()) return

  try {
    const userId = getCurrentUserId()
    if (userId) {
      const request: CreateCommentRequest = {
        taskId: props.taskId,
        content: comment.replyContent,
        parentCommentId: comment.commentId,
      }
      await commentService.createComment(request, userId)
      comment.replyContent = ''
      comment.showReply = false
      await loadComments()
    }
  } catch (error) {
    console.error('Error replying to comment:', error)
    alert('Có lỗi xảy ra khi trả lời bình luận')
  }
}

const toggleReply = (comment: ExtendedComment) => {
  comment.showReply = !comment.showReply
  if (!comment.replyContent) {
    comment.replyContent = ''
  }
}

const toggleLike = async (comment: ExtendedComment) => {
  // TODO: Implement like/unlike API
  comment.isLiked = !comment.isLiked
  comment.likesCount = (comment.likesCount || 0) + (comment.isLiked ? 1 : -1)
}

const editComment = (comment: ExtendedComment) => {
  comment.editing = true
  comment.editContent = comment.content
}

const cancelEdit = (comment: ExtendedComment) => {
  comment.editing = false
  comment.editContent = comment.content
}

const saveComment = async (comment: ExtendedComment) => {
  try {
    await commentService.updateComment(comment.commentId, comment.editContent || comment.content)
    comment.content = comment.editContent || comment.content
    comment.editing = false
  } catch (error) {
    console.error('Error updating comment:', error)
    alert('Có lỗi xảy ra khi cập nhật bình luận')
  }
}

const deleteComment = async (commentId: number) => {
  if (!confirm('Bạn có chắc chắn muốn xóa bình luận này?')) return

  try {
    await commentService.deleteComment(commentId)
    await loadComments()
  } catch (error) {
    console.error('Error deleting comment:', error)
    alert('Có lỗi xảy ra khi xóa bình luận')
  }
}

onMounted(() => {
  loadComments()
})
</script>

