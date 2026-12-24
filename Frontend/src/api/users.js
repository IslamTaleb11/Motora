import http from './http.js'

// GET /api/users?PageNumber=&PageSize=&Search=
// Returns UserPagedResponseDTO: { Items, PageNumber, PageSize, TotalCount, TotalPages }
export async function getUsers(params = {}) {
  const response = await http.get('/users', { params })
  return response.data
}

// GET /api/users/me -> CurrentUserDTO { UserId, FirstName, LastName, Email, Role, IsActive }
export async function getCurrentUser() {
  const response = await http.get('/users/me')
  return response.data
}

// PUT /api/users/profile -> { message }
// 400 invalid input, 403 inactive account, 404 user missing, 409 email taken,
// 502 update failed. A 200 can still carry a warning when the email was changed
// but the verification email could not be sent.
export async function updateCurrentUserProfile({ firstName, lastName, email }) {
  const response = await http.put('/users/profile', {
    FirstName: firstName,
    LastName: lastName,
    Email: email,
  })
  return response.data
}

// PUT /api/users/password -> { message } (400 when the old password is wrong)
export async function updateCurrentUserPassword({ oldPassword, newPassword, confirmPassword }) {
  const response = await http.put('/users/password', {
    OldPassword: oldPassword,
    NewPassword: newPassword,
    ConfirmPassword: confirmPassword,
  })
  return response.data
}
