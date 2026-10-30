CREATE TABLE `telemetry_sessions` (
  `id` text PRIMARY KEY NOT NULL,
  `token_hash` text NOT NULL,
  `visitor_id` text NOT NULL,
  `consent_version` text NOT NULL,
  `created_at` text NOT NULL,
  `last_seen_at` text NOT NULL
);
--> statement-breakpoint
CREATE UNIQUE INDEX `telemetry_sessions_token_hash_unique` ON `telemetry_sessions` (`token_hash`);
--> statement-breakpoint
CREATE TABLE `telemetry_runs` (
  `id` text PRIMARY KEY NOT NULL,
  `session_id` text NOT NULL,
  `build` text NOT NULL,
  `latest_sequence` integer NOT NULL,
  `reason` text NOT NULL,
  `half_month_offset` integer NOT NULL,
  `type` text NOT NULL,
  `counts_json` text NOT NULL,
  `job` text NOT NULL,
  `completed` integer NOT NULL DEFAULT 0,
  `created_at` text NOT NULL,
  `updated_at` text NOT NULL,
  FOREIGN KEY (`session_id`) REFERENCES `telemetry_sessions`(`id`) ON UPDATE NO ACTION ON DELETE CASCADE
);
--> statement-breakpoint
CREATE INDEX `telemetry_runs_session_idx` ON `telemetry_runs` (`session_id`);
--> statement-breakpoint
CREATE INDEX `telemetry_runs_build_date_idx` ON `telemetry_runs` (`build`,`created_at`);
--> statement-breakpoint
CREATE TABLE `telemetry_observations` (
  `run_id` text NOT NULL,
  `rule_version` text NOT NULL,
  `occurrence_id` text NOT NULL,
  `choice_id` text NOT NULL,
  `question_id` text NOT NULL,
  `activity_id` text NOT NULL,
  `side` text NOT NULL,
  `origin` text NOT NULL,
  `counted` integer NOT NULL,
  `half_month_offset` integer NOT NULL,
  `slot_index` integer NOT NULL,
  `availability_known` integer NOT NULL,
  `alternatives_json` text NOT NULL,
  `last_sequence` integer NOT NULL,
  `created_at` text NOT NULL,
  `updated_at` text NOT NULL,
  PRIMARY KEY (`run_id`,`rule_version`,`occurrence_id`),
  FOREIGN KEY (`run_id`) REFERENCES `telemetry_runs`(`id`) ON UPDATE NO ACTION ON DELETE CASCADE
);
--> statement-breakpoint
CREATE INDEX `telemetry_observations_rule_choice_idx` ON `telemetry_observations` (`rule_version`,`choice_id`);
