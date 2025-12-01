# API Test Checklist

## 🔴 Critical APIs - Cần test ngay

### 1. Admin Cancel Class APIs

#### 1.1. Admin Cancel Class (Toàn bộ lớp)
**Endpoint:** `POST /tpedu/v1/admin/classes/{classId}/cancel`  
**Role:** Admin  
**Request Body:**
```json
{
  "reason": 0,  // 0-7: SystemError, TutorFault, StudentFault, MutualConsent, PolicyViolation, DuplicateClass, IncorrectInfo, Other
  "note": "Lý do chi tiết (optional)"
}
```

**Test Cases:**
- [ ] SystemError (reason=0) - Chưa dạy → Refund 100% escrow + deposit
- [ ] SystemError (reason=0) - Đã dạy → Refund 100% escrow + deposit
- [ ] TutorFault (reason=1) - Chưa dạy → Refund 100% escrow, forfeit deposit
- [ ] TutorFault (reason=1) - Đã dạy → Partial release + partial refund, forfeit deposit
- [ ] StudentFault (reason=2) - Chưa dạy → No refund escrow, refund deposit
- [ ] StudentFault (reason=2) - Đã dạy → Partial release, no refund escrow, refund deposit
- [ ] MutualConsent (reason=3) - Chưa dạy → Refund 80% escrow, refund deposit
- [ ] MutualConsent (reason=3) - Đã dạy → Partial release + 80% refund remaining, refund deposit
- [ ] PolicyViolation (reason=4) → Refund 100% escrow + deposit
- [ ] DuplicateClass (reason=5) → Refund 100% escrow + deposit
- [ ] IncorrectInfo (reason=6) → Refund 100% escrow + deposit
- [ ] Other (reason=7) → Refund 100% escrow + deposit
- [ ] Invalid classId → 404
- [ ] Invalid token → 401
- [ ] Non-admin token → 403
- [ ] Class đã Completed → 400
- [ ] Class đã Cancelled → 400
- [ ] Verify notifications được gửi
- [ ] Verify future lessons bị xóa
- [ ] Verify class status = Cancelled

#### 1.2. Admin Cancel Student Enrollment (Group Class)
**Endpoint:** `POST /tpedu/v1/admin/classes/{classId}/students/{studentId}/cancel`  
**Role:** Admin  
**Request Body:**
```json
{
  "reason": 0,  // 0-7
  "note": "Lý do chi tiết (optional)"
}
```

**Test Cases:**
- [ ] SystemError → Refund escrow cho học sinh
- [ ] TutorFault → Refund escrow cho học sinh
- [ ] StudentFault → Refund escrow cho học sinh
- [ ] MutualConsent → Refund escrow cho học sinh
- [ ] PolicyViolation → Refund escrow cho học sinh
- [ ] DuplicateClass → Refund escrow cho học sinh
- [ ] IncorrectInfo → Refund escrow cho học sinh
- [ ] Other → Refund escrow cho học sinh
- [ ] Invalid classId → 404
- [ ] Invalid studentId → 404
- [ ] Class 1-1 (StudentLimit=1) → 400
- [ ] Verify ClassAssign.PaymentStatus = Refunded
- [ ] Verify CurrentStudentCount giảm
- [ ] Verify notification gửi cho học sinh

---

### 2. Tutor Cancel Class API

#### 2.1. Tutor Cancel Class (Sớm hoặc Bỏ giữa chừng)
**Endpoint:** `PATCH /tutor/classes/{id}/cancel`  
**Role:** Tutor  
**Request Body:**
```json
{
  "reason": "Lý do hủy (optional)"
}
```

**Test Cases:**
- [ ] Cancel sớm (chưa dạy) → Refund 100% escrow, forfeit deposit
- [ ] Cancel sớm (chưa dạy) → Verify future lessons bị xóa
- [ ] Bỏ giữa chừng (đã dạy) → Partial release, partial refund, forfeit deposit
- [ ] Bỏ giữa chừng (đã dạy) → Verify % release đúng
- [ ] Invalid classId → 404
- [ ] Không phải tutor của lớp → 401
- [ ] Class đã Completed → 400
- [ ] Class đã Cancelled → 400
- [ ] Verify notifications được gửi
- [ ] Verify class status = Cancelled

---

### 3. Complete Class API

#### 3.1. Complete Class (≥80% completed)
**Endpoint:** `PATCH /tutor/classes/{id}/complete`  
**Role:** Tutor  
**Request Body:** None

**Test Cases:**
- [ ] Complete với ≥80% completed lessons → Success
- [ ] Complete với <80% completed lessons → 400 Bad Request
- [ ] Complete với 0 lessons → 400 Bad Request
- [ ] Complete class đã Completed → 400
- [ ] Complete class không Ongoing → 400
- [ ] Duplicate prevention - Complete 2 lần → 400
- [ ] Verify escrow được release
- [ ] Verify deposit được refund
- [ ] Verify class status = Completed
- [ ] Verify notifications được gửi

---

### 4. Student Cancel Enrollment API

#### 4.1. Student Withdraw From Class
**Endpoint:** `DELETE /student/classes/{classId}`  
**Role:** Student  
**Request Body:** None

**Test Cases:**
- [ ] Withdraw với escrow Held → Refund 100%
- [ ] Withdraw với escrow PartiallyReleased → Refund phần còn lại
- [ ] Withdraw từ group class → Success
- [ ] Withdraw từ class 1-1 → Success (sẽ set class về Pending)
- [ ] Invalid classId → 404
- [ ] Chưa enroll vào class → 404
- [ ] Class đã Completed → 400
- [ ] Class đã Cancelled → 400
- [ ] Verify ClassAssign bị xóa
- [ ] Verify CurrentStudentCount giảm
- [ ] Verify nếu không còn học sinh → class status = Pending, xóa future lessons

---

## 🟡 Important APIs - Nên test

### 5. Escrow APIs

#### 5.1. Pay Escrow
**Endpoint:** `POST /tpedu/v1/escrow/pay`  
**Role:** Student, Parent, Admin

#### 5.2. Release Escrow
**Endpoint:** `POST /tpedu/v1/escrow/{id}/release`  
**Role:** Admin

#### 5.3. Refund Escrow
**Endpoint:** `POST /tpedu/v1/escrow/{id}/refund`  
**Role:** Admin

#### 5.4. Partial Release Escrow
**Endpoint:** `POST /tpedu/v1/escrow/{id}/partial-release`  
**Role:** Admin

#### 5.5. Partial Refund Escrow
**Endpoint:** `POST /tpedu/v1/escrow/{id}/partial-refund`  
**Role:** Admin

---

## 📋 Test Scenarios theo Flow

### Scenario 1: Admin Cancel Class - SystemError (chưa dạy)
1. Tạo class với tutor và students
2. Students đã pay escrow
3. Tutor đã pay deposit
4. Admin cancel với reason = SystemError
5. **Expected:**
   - Refund 100% escrow cho tất cả students
   - Refund 100% deposit cho tutor
   - Class status = Cancelled
   - Future lessons bị xóa
   - Notifications gửi cho tutor và students

### Scenario 2: Admin Cancel Class - TutorFault (đã dạy)
1. Tạo class và đã có 3/10 lessons completed
2. Admin cancel với reason = TutorFault
3. **Expected:**
   - Partial release 30% cho tutor
   - Partial refund 70% cho students
   - Forfeit deposit về admin
   - Class status = Cancelled

### Scenario 3: Tutor Cancel Sớm
1. Tạo class, students đã pay
2. Tutor chưa dạy buổi nào
3. Tutor cancel class
4. **Expected:**
   - Refund 100% escrow cho students
   - Forfeit deposit về admin
   - Class status = Cancelled

### Scenario 4: Tutor Bỏ Giữa Chừng
1. Tạo class, đã dạy 5/10 lessons
2. Tutor cancel class
3. **Expected:**
   - Partial release 50% cho tutor
   - Partial refund 50% cho students
   - Forfeit deposit về admin

### Scenario 5: Student Withdraw
1. Student enroll vào group class
2. Student đã pay escrow
3. Student withdraw
4. **Expected:**
   - Refund 100% escrow cho student
   - ClassAssign bị xóa
   - CurrentStudentCount giảm

### Scenario 6: Complete Class ≥80%
1. Tạo class với 10 lessons
2. Complete 8 lessons (80%)
3. Tutor complete class
4. **Expected:**
   - Success, release escrow, refund deposit

### Scenario 7: Complete Class <80%
1. Tạo class với 10 lessons
2. Complete 6 lessons (60%)
3. Tutor complete class
4. **Expected:**
   - 400 Bad Request: "Yêu cầu hoàn thành ít nhất 80%..."

### Scenario 8: Duplicate Prevention
1. Complete class lần 1 → Success
2. Complete class lần 2
3. **Expected:**
   - 400 Bad Request: "Lớp học đã được đánh dấu hoàn thành rồi"

---

## 🔍 Validation Tests

### Authentication & Authorization
- [ ] Missing token → 401
- [ ] Invalid token → 401
- [ ] Wrong role → 403
- [ ] Expired token → 401

### Input Validation
- [ ] Invalid classId format
- [ ] Invalid studentId format
- [ ] Invalid reason enum value
- [ ] Missing required fields
- [ ] Empty strings
- [ ] Null values

### Business Logic Validation
- [ ] Class không tồn tại → 404
- [ ] Class đã Completed → 400
- [ ] Class đã Cancelled → 400
- [ ] Không có quyền (không phải owner) → 401
- [ ] Escrow không tồn tại → 400
- [ ] Deposit không tồn tại → 400

---

## 💰 Financial Tests

### Escrow Tests
- [ ] Verify escrow amount calculations
- [ ] Verify partial release calculations
- [ ] Verify partial refund calculations
- [ ] Verify wallet balance updates
- [ ] Verify transaction records

### Deposit Tests
- [ ] Verify deposit refund amount
- [ ] Verify deposit forfeit amount
- [ ] Verify system wallet receives forfeit

---

## 📊 Database State Tests

### After Cancel Class
- [ ] Class.Status = Cancelled
- [ ] Future lessons deleted
- [ ] Future schedule entries deleted
- [ ] Escrow status updated
- [ ] Deposit status updated
- [ ] Notifications created

### After Complete Class
- [ ] Class.Status = Completed
- [ ] Escrow status = Released
- [ ] Deposit status = Refunded
- [ ] Notifications created

### After Student Withdraw
- [ ] ClassAssign deleted
- [ ] CurrentStudentCount decreased
- [ ] Escrow status = Refunded
- [ ] If no students left → Class.Status = Pending

---

## 🔔 Notification Tests

- [ ] Notification gửi cho tutor khi cancel
- [ ] Notification gửi cho students khi cancel
- [ ] Notification gửi cho student khi withdraw
- [ ] Notification gửi khi complete class
- [ ] Verify notification content đúng

---

## 📝 Notes

- Tất cả APIs cần test với cả **group class** và **1-1 class**
- Test với các trạng thái khác nhau: Pending, Active, Ongoing, Completed, Cancelled
- Test với escrow status: Held, PartiallyReleased, Released, Refunded
- Test với deposit status: Held, Refunded, Forfeited
- Verify transaction logs
- Verify wallet balances
- Test concurrent requests (nếu có)

