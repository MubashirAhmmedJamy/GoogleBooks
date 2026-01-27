pipeline {
  agent {
    kubernetes {
      yaml """
apiVersion: v1
kind: Pod
spec:
  containers:
  - name: kaniko
    image: gcr.io/kaniko-project/executor:latest
<<<<<<< HEAD
    args:
    - --context=.
    - --dockerfile=Dockerfile
    - --destination=mubashirjamy/googlebooks:\${BUILD_NUMBER}
=======
    command:
    - sleep
    args:
    - 999999
>>>>>>> 0aa23b2 (Jenkinsfile fixed)
    volumeMounts:
    - name: docker-config
      mountPath: /kaniko/.docker
  volumes:
  - name: docker-config
    secret:
      secretName: dockerhub-creds
"""
<<<<<<< HEAD
    }
  }
  stages {
    stage('Build & Push') {
      steps {
        container('kaniko') {
          sh '/kaniko/executor'
=======
    }
  }

  stages {
    stage('Checkout Code') {
      steps {
        // Clone the Git repo into the workspace
        checkout scm
      }
    }

    stage('Build & Push Docker Image') {
      steps {
        container('kaniko') {
          sh """
            /kaniko/executor \
              --context=\$(pwd) \
              --dockerfile=Dockerfile \
              --destination=mubashirjamy/googlebooks:\${BUILD_NUMBER} \
              --destination=mubashirjamy/googlebooks:latest
          """
>>>>>>> 0aa23b2 (Jenkinsfile fixed)
        }
      }
    }
  }
}
