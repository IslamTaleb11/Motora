const article = (sections, related = []) => ({ sections, related })

export default {
  'administration/user-accounts': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'User accounts identify people who sign in to Motora. Account setup includes authentication, account status, employee association when applicable, and an assigned role.' },
    ] },
    { id: 'accounts', title: 'Managing user accounts', blocks: [
      { type: 'paragraph', text: 'Where account administration is implemented in the deployment, use it to review account identity, assigned role, active status, and login security. Do not create duplicate accounts for an employee who already has a record.' },
    ] },
    { id: 'activate-deactivate', title: 'Activating and deactivating accounts', blocks: [
      { type: 'paragraph', text: 'An inactive account should not be expected to use protected Motora features. Reactivate only when authorized. Confirm whether the employee record should also remain active before changing both states.' },
      { type: 'callout', tone: 'warning', title: 'Do not confuse account and employee status', text: 'Account login state and employee assignment state are related concepts, but they are not necessarily the same record.' },
    ] },
    { id: 'security', title: 'Login and password security', blocks: [
      { type: 'list', ordered: false, items: ['Use a unique password and do not share account credentials.', 'Refresh the session through the normal login or token flow instead of bypassing authentication.', 'Report unexpected sign-in activity or password errors to an authorized administrator.', 'Sign out on a shared workshop device.'] },
    ] },
  ], ['getting-started/user-roles-permissions', 'administration/roles-and-permissions', 'administration/account-settings']),

  'administration/roles-and-permissions': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'Motora defines roles for Pending, Admin, Manager, Mechanic, Receptionist, and Accountant. A role communicates the intended responsibility of an account.' },
    ] },
    { id: 'permissions', title: 'Roles and permissions', blocks: [
      { type: 'list', ordered: false, items: ['Pending: no confirmed operational role.', 'Admin: administration and system-level responsibility.', 'Manager: operational supervision.', 'Mechanic: assigned workshop repair work.', 'Receptionist: customer and intake operations.', 'Accountant: financial and payment operations.'] },
    ] },
    { id: 'limits', title: 'Permission limits', blocks: [
      { type: 'paragraph', text: 'Role assignments alone do not prove a specific button is available. Authorization can depend on the account, employee status, feature route, and backend checks. If an authorized operation is rejected, verify the account role and session before changing system data.' },
    ] },
  ], ['administration/user-accounts', 'employees-payroll/employees', 'getting-started/user-roles-permissions']),

  'administration/account-settings': article([
    { id: 'overview', title: 'Overview', blocks: [
      { type: 'paragraph', text: 'Account settings cover the information and security settings available to the signed-in user. The current frontend includes a settings route, but its final field set should be verified in the deployed application before detailed instructions are published.' },
      { type: 'callout', tone: 'warning', title: 'Settings content pending UI verification', text: 'Do not assume that profile editing, password change, notification preferences, or branch settings are implemented unless they are present in the live settings page.' },
    ] },
    { id: 'session', title: 'Session management', blocks: [
      { type: 'paragraph', text: 'Motora uses authentication tokens and may refresh an expired session. If a session cannot be refreshed, the application returns the user to sign-in. Sign out and refresh only through normal account actions.' },
    ] },
    { id: 'password', title: 'Password and login security', blocks: [
      { type: 'list', ordered: false, items: ['Use the existing password reset or login workflow for password recovery.', 'Do not share a reset link or account credential.', 'If login is rejected, verify the email, password, account status, and role before repeated attempts.', 'Use Logout on shared or public workshop devices.'] },
    ] },
  ], ['administration/user-accounts', 'administration/roles-and-permissions']),
}
